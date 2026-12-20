using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using Chatbot.Models;
using Chatbot.Services;

namespace Chatbot
{
    /// <summary>
    /// Ana pencere. Sadece arayüzle ilgilenir: kullanıcıdan mesajı alır, servise verir, sonucu gösterir.
    /// HTTP'nin, JSON'un, model sunucusunun varlığından haberi yoktur; o işler IChatServisi'nin.
    /// </summary>
    public partial class AnaForm : Form
    {
        private readonly IChatServisi _chat;

        // Devam eden isteği iptal edebilmek için. İstek yokken null'dur.
        private CancellationTokenSource? _iptalKaynagi;

        // Designer parametresiz kurucu ister; o da gerçek servisi kullanır.
        public AnaForm() : this(new ChatServisi()) { }

        // Servisi dışarıdan almak (dependency injection): test ederken sahte bir servis verebiliriz.
        public AnaForm(IChatServisi chat)
        {
            InitializeComponent();
            _chat = chat;

            cmbRol.DataSource = RolSablonu.Hepsi.ToList();
            cmbRol.SelectedIndex = 0; // Ders asistanı
        }

        // ---------------------------------------------------------------- Form olayları

        // async void SADECE olay (event) metotlarında kullanılır; diğer yerlerde async Task yazılır.
        private async void AnaForm_Load(object? sender, EventArgs e)
        {
            BilgiYaz("Merhaba! Ben bilgisayarında yerel çalışan bir dil modeliyle (Qwen) konuşan sohbet botuyum. " +
                     "Bir şey yazıp Enter'a basın. Komutlar için /yardim yazın.");
            await ModelleriYukleAsync();
            txtMesaj.Focus();
        }

        private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _iptalKaynagi?.Cancel(); // Süren istek varsa iptal et
            _chat.Dispose();         // HttpClient'ı serbest bırak
        }

        private async void btnGonder_Click(object? sender, EventArgs e) => await GonderAsync();

        private async void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            // Enter gönderir, Shift+Enter yeni satıra geçer.
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true; // TextBox'a satır sonu eklenmesin
                if (btnGonder.Enabled)
                    await GonderAsync();
            }
        }

        private void btnIptal_Click(object? sender, EventArgs e) => _iptalKaynagi?.Cancel();

        private async void btnModelYenile_Click(object? sender, EventArgs e) => await ModelleriYukleAsync();

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            var onay = MessageBox.Show("Konuşma geçmişi silinsin mi? Bot önceki mesajları unutacak.",
                "Geçmişi temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
                GecmisiTemizle();
        }

        private async void btnKaydet_Click(object? sender, EventArgs e)
        {
            if (_chat.Gecmis.Count == 0)
            {
                MessageBox.Show("Kaydedilecek bir konuşma yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Sohbet dosyası (*.json)|*.json",
                FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}.json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                await GecmisDosyaServisi.KaydetAsync(dialog.FileName, _chat.Gecmis);
                DurumYaz($"Konuşma kaydedildi: {Path.GetFileName(dialog.FileName)}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAc_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = "Sohbet dosyası (*.json)|*.json" };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                List<Mesaj> mesajlar = await GecmisDosyaServisi.YukleAsync(dialog.FileName);
                _chat.GecmisiYukle(mesajlar);
                SohbetiYenidenCiz();
                DurumYaz($"{_chat.Gecmis.Count} mesaj yüklendi. Sohbete kaldığınız yerden devam edebilirsiniz.");
            }
            catch (JsonException)
            {
                MessageBox.Show("Bu dosya geçerli bir sohbet dosyası değil.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya okunamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------- Asıl iş

        private async Task GonderAsync()
        {
            string metin = txtMesaj.Text.Trim();
            if (metin.Length == 0)
                return;

            // "/" ile başlayan mesajlar modele gitmez, uygulama komutu olarak çalışır.
            if (metin.StartsWith('/'))
            {
                KomutCalistir(metin);
                txtMesaj.Clear();
                return;
            }

            // Arayüzdeki seçimleri servise aktar (her istekte güncel değer kullanılsın).
            _chat.Model = cmbModel.Text.Trim();
            _chat.SistemTalimati = (cmbRol.SelectedItem as RolSablonu)?.Talimat ?? string.Empty;

            txtMesaj.Clear();
            MesajYaz(new Mesaj(Roller.Kullanici, metin));
            MesgulModu(true);

            _iptalKaynagi = new CancellationTokenSource();
            var kronometre = Stopwatch.StartNew();
            try
            {
                // await: istek sürerken UI thread serbest kalır, form donmaz.
                await _chat.GonderAsync(metin, _iptalKaynagi.Token);
                MesajYaz(_chat.Gecmis[^1]); // ^1 = son eleman, yani botun cevabı
                DurumYaz($"Cevap {kronometre.Elapsed.TotalSeconds:0.0} sn'de geldi · bağlamdaki mesaj sayısı: {_chat.Gecmis.Count}");
            }
            catch (OperationCanceledException)
            {
                BilgiYaz("İstek iptal edildi. Mesajınız kutuya geri kondu.");
                txtMesaj.Text = metin;
                DurumYaz("İptal edildi");
            }
            catch (ChatHatasiException ex)
            {
                BilgiYaz("⚠ " + ex.Message);
                txtMesaj.Text = metin; // Kullanıcı tekrar yazmak zorunda kalmasın
                DurumYaz("Hata: mesaj gönderilemedi");
                MessageBox.Show(ex.Message, "Sohbet hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                // Hata da olsa iptal de olsa burası çalışır: arayüzü her durumda eski haline getir.
                _iptalKaynagi.Dispose();
                _iptalKaynagi = null;
                MesgulModu(false);
                txtMesaj.SelectionStart = txtMesaj.TextLength;
                txtMesaj.Focus();
            }
        }

        private async Task ModelleriYukleAsync()
        {
            string oncekiSecim = cmbModel.Text;
            DurumYaz("Yüklü modeller alınıyor...");
            try
            {
                IReadOnlyList<string> modeller = await _chat.ModelleriGetirAsync();
                cmbModel.Items.Clear();
                foreach (string ad in modeller)
                    cmbModel.Items.Add(ad);

                if (modeller.Count == 0)
                {
                    cmbModel.Text = _chat.Model;
                    BilgiYaz("Sunucu açık ama hiç model yüklü değil. Komut satırında bir model yükleyin: foundry model load qwen3-4b");
                    DurumYaz("Yüklü model yok");
                    return;
                }

                // Önceki seçim hâlâ listedeyse onu koru, yoksa ilk modeli seç.
                int index = cmbModel.Items.IndexOf(oncekiSecim);
                cmbModel.SelectedIndex = index >= 0 ? index : 0;
                DurumYaz($"{modeller.Count} model bulundu");
            }
            catch (ChatHatasiException ex)
            {
                if (string.IsNullOrWhiteSpace(cmbModel.Text))
                    cmbModel.Text = _chat.Model; // ayarlar.json'daki ad, sunucu sonradan açılırsa işe yarar
                BilgiYaz("⚠ " + ex.Message + " Sunucuyu açtıktan sonra ↻ butonuna basın.");
                DurumYaz("Model sunucusuna ulaşılamadı");
            }
        }

        private void KomutCalistir(string komut)
        {
            switch (komut.ToLowerInvariant())
            {
                case "/temizle":
                    GecmisiTemizle();
                    break;
                case "/yardim":
                case "/yardım":
                    BilgiYaz("Komutlar:\n" +
                             "  /temizle  → konuşma geçmişini siler\n" +
                             "  /gecmis   → bağlamda kaç mesaj olduğunu gösterir\n" +
                             "  /yardim   → bu listeyi gösterir");
                    break;
                case "/gecmis":
                case "/geçmiş":
                    BilgiYaz($"Bağlamda {_chat.Gecmis.Count} mesaj var. Modele en fazla son {ChatServisi.AzamiBaglamMesaji} mesaj gönderilir.");
                    break;
                default:
                    BilgiYaz($"Bilinmeyen komut: {komut}. Komutları görmek için /yardim yazın.");
                    break;
            }
        }

        private void GecmisiTemizle()
        {
            _chat.GecmisiTemizle();
            rtbSohbet.Clear();
            BilgiYaz("Geçmiş temizlendi. Yeni bir konuşma başladı; bot önceki mesajları hatırlamaz.");
            DurumYaz("Geçmiş temizlendi");
        }

        // ---------------------------------------------------------------- Arayüz yardımcıları

        /// <summary>İstek sürerken kullanıcının yeni istek atmasını ve geçmişi değiştirmesini engeller.</summary>
        private void MesgulModu(bool mesgul)
        {
            btnGonder.Enabled = !mesgul;
            btnIptal.Enabled = mesgul;
            btnTemizle.Enabled = !mesgul;
            btnAc.Enabled = !mesgul;
            btnKaydet.Enabled = !mesgul;
            btnModelYenile.Enabled = !mesgul;
            cmbModel.Enabled = !mesgul;
            cmbRol.Enabled = !mesgul;
            txtMesaj.ReadOnly = mesgul;
            prgBekleme.Visible = mesgul;
            Cursor = mesgul ? Cursors.AppStarting : Cursors.Default;
            if (mesgul)
                DurumYaz("Bot düşünüyor... (ilk mesajda model belleğe yüklendiği için biraz sürebilir)");
        }

        private void SohbetiYenidenCiz()
        {
            rtbSohbet.Clear();
            foreach (Mesaj m in _chat.Gecmis)
                MesajYaz(m);
        }

        /// <summary>Bir mesajı başlığı renkli ve kalın olacak şekilde sohbet alanının sonuna ekler.</summary>
        private void MesajYaz(Mesaj mesaj)
        {
            bool kullaniciMi = mesaj.Rol == Roller.Kullanici;
            string baslik = kullaniciMi ? "Sen" : "Bot";
            Color renk = kullaniciMi ? Color.RoyalBlue : Color.SeaGreen;

            RenkliEkle($"{baslik}  ·  {mesaj.Zaman:HH:mm}\n", renk, FontStyle.Bold);
            // Botun cevabındaki Markdown işaretleri sadece ekranda temizlenir; geçmişteki metin değişmez.
            string icerik = kullaniciMi ? mesaj.Icerik : MarkdownTemizle(mesaj.Icerik);
            RenkliEkle(icerik + "\n\n", Color.Black, FontStyle.Regular);
        }

        /// <summary>
        /// Model "düz metin yaz" talimatına rağmen bazen Markdown kullanır. RichTextBox bunu biçimlendiremez,
        /// yıldızlar ve diyezler olduğu gibi görünür. Bu yüzden en sık işaretleri ekrana yazmadan önce sileriz:
        /// **kalın**, __kalın__, `kod`, satır başındaki ### başlıklar, --- çizgileri ve ``` kod çitleri.
        /// </summary>
        private static string MarkdownTemizle(string metin)
        {
            metin = Regex.Replace(metin, @"^\s*```[^\n]*\n?", string.Empty, RegexOptions.Multiline); // ```csharp satırları
            metin = Regex.Replace(metin, @"^#{1,6}\s+", string.Empty, RegexOptions.Multiline);         // ### Başlık
            metin = Regex.Replace(metin, @"\*\*(.+?)\*\*", "$1");                                         // **kalın**
            metin = Regex.Replace(metin, @"__(.+?)__", "$1");                                             // __kalın__
            metin = Regex.Replace(metin, @"`([^`\n]+)`", "$1");                                          // `kod`
            metin = Regex.Replace(metin, @"^\s*(-{3,}|\*{3,})\s*$", string.Empty, RegexOptions.Multiline); // --- ayırıcı çizgi
            return metin.Trim();
        }

        /// <summary>Uygulamanın kendi bilgilendirme mesajları (modelden gelmez, geçmişe eklenmez).</summary>
        private void BilgiYaz(string metin)
        {
            RenkliEkle(metin + "\n\n", Color.DimGray, FontStyle.Italic);
        }

        private void RenkliEkle(string metin, Color renk, FontStyle stil)
        {
            // RichTextBox'ta biçim, "seçili alan"a uygulanır: imleci sona götürüp biçimi ayarlıyor, sonra yazıyoruz.
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, stil);
            rtbSohbet.SelectionIndent = 12;      // metin sol kenara yapışmasın
            rtbSohbet.SelectionRightIndent = 12;
            rtbSohbet.AppendText(metin);
            rtbSohbet.ScrollToCaret(); // En son mesaj görünsün
        }

        private void DurumYaz(string metin) => lblDurum.Text = metin;
    }
}
