namespace Chatbot.Models
{
    /// <summary>
    /// ayarlar.json dosyasının C# karşılığı. Sunucu adresi ve model adı kodun içine gömülmez,
    /// böylece port değişince veya başka bir model kullanılınca yeniden derlemek gerekmez.
    /// </summary>
    public class UygulamaAyarlari
    {
        /// <summary>
        /// OpenAI uyumlu sunucunun adresi, sonu "/v1/" ile biter (ör. "http://localhost:1234/v1/").
        /// "otomatik" yazılırsa Foundry Local'ın o anki adresi "foundry server status" ile bulunur.
        /// </summary>
        public string SunucuAdresi { get; set; } = OtomatikAdres;

        public const string OtomatikAdres = "otomatik";

        /// <summary>Model listesi alınamazsa kullanılacak varsayılan model.</summary>
        public string Model { get; set; } = "qwen3-4b";

        /// <summary>
        /// Qwen3 cevap vermeden önce uzun uzun "düşünür" (&lt;think&gt;). true ise son kullanıcı mesajının sonuna "/no_think" eklenir;
        /// cevaplar yaklaşık 10 kat hızlı gelir.
        /// </summary>
        public bool DusunmeyiKapat { get; set; } = true;

        /// <summary>Bir cevap için en fazla kaç saniye beklenir.</summary>
        public int ZamanAsimiSaniye { get; set; } = 180;

        /// <summary>
        /// Bulut tabanlı bir API kullanılırsa anahtar buraya yazılır. Yerel sunucuda boş kalır.
        /// ayarlar.json repoya girdiği için gerçek anahtarı ayarlar.Local.json dosyasına yazın (.gitignore'da).
        /// </summary>
        public string ApiAnahtari { get; set; } = string.Empty;
    }
}
