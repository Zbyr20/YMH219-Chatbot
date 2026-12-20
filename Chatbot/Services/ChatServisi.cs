using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>
    /// OpenAI uyumlu bir sohbet API'siyle konuşan servis. Varsayılan olarak bilgisayarda yerel çalışan
    /// Microsoft Foundry Local'daki Qwen modeline bağlanır (adresini FoundryKesifServisi bulur); aynı kod LM Studio, llama.cpp veya bulut API ile de çalışır.
    /// Sorumlulukları:
    ///   1) Konuşma geçmişini tutmak (bağlam yönetimi),
    ///   2) Geçmişi JSON gövdeye çevirip POST /v1/chat/completions isteği göndermek,
    ///   3) Gelen JSON cevabı çözüp geçmişe eklemek,
    ///   4) Teknik hataları ChatHatasiException'a çevirmek.
    /// Arayüzle (Form, MessageBox...) ilgili tek satır içermez.
    /// </summary>
    public class ChatServisi : IChatServisi
    {
        /// <summary>
        /// Modele en fazla bu kadar son mesaj gönderilir. Modellerin bir "bağlam penceresi" (context window) sınırı
        /// vardır; geçmiş sonsuza kadar büyürse istekler yavaşlar ve sonunda sığmaz.
        /// </summary>
        public const int AzamiBaglamMesaji = 30;

        private static readonly JsonSerializerOptions JsonAyarlari = new(JsonSerializerDefaults.Web);

        // Qwen3 gibi "düşünen" modeller cevabın başına <think>...</think> içinde akıl yürütmesini yazabilir.
        private static readonly Regex DusunceEtiketi = new(@"<think>.*?</think>", RegexOptions.Singleline);

        private readonly HttpClient _http;
        private readonly List<Mesaj> _gecmis = new();
        private readonly bool _otomatikAdres;
        private readonly bool _dusunmeyiKapat;

        // Sunucunun "…/v1/" adresi. Otomatik modda ilk istekte bulunur; bağlantı koparsa null yapılır ve yeniden aranır.
        private Uri? _sunucu;

        public string Model { get; set; }
        public string SistemTalimati { get; set; } = string.Empty;

        /// <summary>Kullanıcıya gösterilecek adres (henüz bulunmadıysa "otomatik").</summary>
        public string SunucuAdresi => _sunucu?.ToString() ?? UygulamaAyarlari.OtomatikAdres;

        // List'i doğrudan dışarı vermiyoruz; dışarıdaki kod geçmişe Add/Remove yapamasın (kapsülleme).
        public IReadOnlyList<Mesaj> Gecmis => _gecmis;

        public ChatServisi() : this(AyarServisi.Yukle()) { }

        public ChatServisi(UygulamaAyarlari ayarlar)
        {
            Model = ayarlar.Model;
            _dusunmeyiKapat = ayarlar.DusunmeyiKapat;
            _otomatikAdres = ayarlar.SunucuAdresi == UygulamaAyarlari.OtomatikAdres;
            if (!_otomatikAdres)
                _sunucu = new Uri(ayarlar.SunucuAdresi);

            _http = new HttpClient
            {
                // Yerel modeller ilk istekte belleğe yüklenirken bir dakikayı geçebilir; süreyi geniş tutuyoruz.
                Timeout = TimeSpan.FromSeconds(ayarlar.ZamanAsimiSaniye)
            };

            // Bulut API kullanılırsa anahtar "Authorization: Bearer <anahtar>" başlığıyla gider. Yerelde boştur.
            if (!string.IsNullOrWhiteSpace(ayarlar.ApiAnahtari))
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ayarlar.ApiAnahtari);
        }

        public async Task<string> GonderAsync(string kullaniciMesaji, CancellationToken iptal = default)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
                throw new ArgumentException("Mesaj boş olamaz.", nameof(kullaniciMesaji));
            if (string.IsNullOrWhiteSpace(Model))
                throw new ChatHatasiException("Önce bir model seçin veya model adını yazın.");

            // 1) Kullanıcının mesajını geçmişe ekle. Model "hafızasız"dır; bağlamı biz her istekte göndeririz.
            _gecmis.Add(new Mesaj(Roller.Kullanici, kullaniciMesaji.Trim()));
            bool basarili = false;

            try
            {
                // 2) İstek gövdesini hazırla ve POST et. PostAsJsonAsync nesneyi JSON'a çevirip gönderir.
                Uri sunucu = await SunucuyuBulAsync(iptal);
                var istek = new SohbetIstegi(Model, IstekMesajlariniHazirla(), Akis: false);
                using HttpResponseMessage yanit = await _http.PostAsJsonAsync(new Uri(sunucu, "chat/completions"), istek, JsonAyarlari, iptal);

                if (!yanit.IsSuccessStatusCode)
                    throw new ChatHatasiException(await HataMesajiOlusturAsync(yanit, iptal));

                // 3) JSON cevabı C# nesnesine çevir. Cevap choices[0].message.content içindedir.
                var cevap = await yanit.Content.ReadFromJsonAsync<SohbetCevabi>(JsonAyarlari, iptal);
                string icerik = DusunceleriTemizle(cevap?.Secenekler.FirstOrDefault()?.Mesaj?.Icerik);
                if (icerik.Length == 0)
                    throw new ChatHatasiException("Model boş bir cevap döndürdü. Tekrar deneyin.");

                // 4) Botun cevabını da geçmişe ekle ki bir sonraki soruda bağlam korunsun.
                _gecmis.Add(new Mesaj(Roller.Asistan, icerik));
                basarili = true;
                return icerik;
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested)
            {
                throw; // Kullanıcı "İptal"e bastı; bunu hata gibi değil, iptal olarak bildiriyoruz.
            }
            catch (TaskCanceledException ex)
            {
                // İptal bizden gelmediyse HttpClient.Timeout dolmuş demektir.
                throw new ChatHatasiException("Model zamanında cevap vermedi (zaman aşımı). Daha kısa bir soru veya daha küçük bir model deneyin.", ex);
            }
            catch (HttpRequestException ex)
            {
                string adres = SunucuAdresi;
                if (_otomatikAdres)
                    _sunucu = null; // Sunucu yeniden başlamış olabilir; bir sonraki denemede yeni portu ara
                throw new ChatHatasiException(
                    $"Model sunucusuna bağlanılamadı ({adres}). Foundry Local'ı başlatın: " +
                    "komut satırında \"foundry server start\", ardından \"foundry model load qwen3-4b\".", ex);
            }
            catch (JsonException ex)
            {
                throw new ChatHatasiException("Sunucudan gelen cevap anlaşılamadı (geçersiz JSON).", ex);
            }
            finally
            {
                // İstek başarısız olduysa, cevabı olmayan kullanıcı mesajını geçmişten geri al.
                // Aksi halde geçmişte arka arkaya iki "user" mesajı birikir ve bağlam bozulur.
                if (!basarili)
                    _gecmis.RemoveAt(_gecmis.Count - 1);
            }
        }

        public async Task<IReadOnlyList<string>> ModelleriGetirAsync(CancellationToken iptal = default)
        {
            try
            {
                Uri sunucu = await SunucuyuBulAsync(iptal);
                var liste = await _http.GetFromJsonAsync<ModelListesi>(new Uri(sunucu, "models"), JsonAyarlari, iptal);
                return liste?.Modeller.Select(m => m.Ad).OrderBy(ad => ad).ToList() ?? new List<string>();
            }
            catch (HttpRequestException ex)
            {
                string adres = SunucuAdresi;
                if (_otomatikAdres)
                    _sunucu = null;
                throw new ChatHatasiException($"Model sunucusuna bağlanılamadı ({adres}); model listesi alınamadı.", ex);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                throw new ChatHatasiException("Model listesi alınırken zaman aşımı oldu.", ex);
            }
            catch (JsonException ex)
            {
                throw new ChatHatasiException("Model listesi anlaşılamadı (geçersiz JSON).", ex);
            }
        }

        public void GecmisiTemizle() => _gecmis.Clear();

        public void GecmisiYukle(IEnumerable<Mesaj> mesajlar)
        {
            _gecmis.Clear();
            // Sistem mesajlarını yüklemiyoruz; talimat her istekte SistemTalimati'ndan eklenir.
            _gecmis.AddRange(mesajlar.Where(m => m.Rol is Roller.Kullanici or Roller.Asistan));
        }

        /// <summary>
        /// Sunucu adresini döndürür. Otomatik modda adres henüz bilinmiyorsa Foundry Local'a sorar.
        /// </summary>
        private async Task<Uri> SunucuyuBulAsync(CancellationToken iptal)
        {
            if (_sunucu != null)
                return _sunucu;

            string? adres = await FoundryKesifServisi.AdresBulAsync(iptal);
            if (adres == null)
                throw new ChatHatasiException(
                    "Foundry Local sunucusu bulunamadı. Komut satırında \"foundry server start\" ve " +
                    "\"foundry model load qwen3-4b\" çalıştırın, sonra ↻ butonuna basın. " +
                    "Başka bir sunucu kullanıyorsanız adresini ayarlar.json dosyasına yazın.");

            _sunucu = new Uri(adres);
            return _sunucu;
        }

        /// <summary>
        /// Modele gidecek mesaj listesini kurar: [sistem talimatı] + son N geçmiş mesajı.
        /// Sistem talimatı geçmişte saklanmaz; böylece rol değiştirildiğinde bir sonraki istekte hemen etkili olur.
        /// </summary>
        private List<ApiMesaj> IstekMesajlariniHazirla()
        {
            var liste = new List<ApiMesaj>();

            if (!string.IsNullOrWhiteSpace(SistemTalimati))
                liste.Add(new ApiMesaj(Roller.Sistem, SistemTalimati));

            foreach (Mesaj m in _gecmis.TakeLast(AzamiBaglamMesaji))
                liste.Add(new ApiMesaj(m.Rol, m.Icerik));

            // Qwen3'e özel: son kullanıcı mesajının sonuna eklenen "/no_think" modelin uzun düşünme bölümünü kapatır.
            // Sadece giden istekte eklenir; geçmişteki mesaj ve ekranda görünen metin değişmez.
            if (_dusunmeyiKapat && liste.Count > 0 && liste[^1].Rol == Roller.Kullanici)
                liste[^1] = liste[^1] with { Icerik = liste[^1].Icerik + " /no_think" };

            return liste;
        }

        /// <summary>
        /// Qwen3'ün &lt;think&gt;...&lt;/think&gt; bölümünü atar; kullanıcı sadece asıl cevabı görür
        /// ve düşünce metni geçmişe (dolayısıyla bir sonraki isteğe) girmez.
        /// </summary>
        private static string DusunceleriTemizle(string? metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return string.Empty;

            string temiz = DusunceEtiketi.Replace(metin, string.Empty);
            int kapanis = temiz.IndexOf("</think>", StringComparison.Ordinal);
            if (kapanis >= 0) // açılış etiketi olmadan yalnız kapanış gelirse öncesini at
                temiz = temiz[(kapanis + "</think>".Length)..];
            return temiz.Trim();
        }

        /// <summary>Başarısız bir HTTP cevabından kullanıcıya gösterilecek Türkçe mesajı üretir.</summary>
        private async Task<string> HataMesajiOlusturAsync(HttpResponseMessage yanit, CancellationToken iptal)
        {
            string govde = await yanit.Content.ReadAsStringAsync(iptal);
            string servisMesaji = HataMetniniBul(govde) ?? yanit.ReasonPhrase ?? "bilinmeyen hata";

            if (servisMesaji.Contains("not loaded", StringComparison.OrdinalIgnoreCase))
                return $"'{Model}' modeli belleğe yüklü değil. Komut satırında yükleyin: foundry model load qwen3-4b";

            if (yanit.StatusCode == HttpStatusCode.NotFound || servisMesaji.Contains("not found", StringComparison.OrdinalIgnoreCase))
                return $"'{Model}' modeli sunucuda bulunamadı veya yüklü değil. Listeden bir model seçin " +
                       $"ya da komut satırında yükleyin: foundry model load {Model}\n(Sunucu: {servisMesaji})";

            return $"Sunucu bir hata döndürdü ({(int)yanit.StatusCode}): {servisMesaji}";
        }

        /// <summary>
        /// OpenAI biçiminde hata gövdesi { "error": { "message": "..." } } şeklindedir; bazı sunucular
        /// { "error": "..." } döndürür. İkisini de okuyabilmek için JsonDocument ile elle bakıyoruz.
        /// </summary>
        private static string? HataMetniniBul(string govde)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(govde);
                if (!belge.RootElement.TryGetProperty("error", out JsonElement hata))
                    return null;
                if (hata.ValueKind == JsonValueKind.String)
                    return hata.GetString();
                if (hata.ValueKind == JsonValueKind.Object && hata.TryGetProperty("message", out JsonElement mesaj))
                    return mesaj.GetString();
            }
            catch (JsonException) { /* Gövde JSON değil */ }
            return string.IsNullOrWhiteSpace(govde) ? null : govde.Trim();
        }

        public void Dispose()
        {
            _http.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
