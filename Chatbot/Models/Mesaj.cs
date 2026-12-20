namespace Chatbot.Models
{
    /// <summary>
    /// Sohbetteki tek bir mesaj. Konuşma geçmişi List&lt;Mesaj&gt; olarak tutulur
    /// ve geçmiş dosyaya kaydedilirken de bu sınıf JSON'a çevrilir.
    /// </summary>
    public class Mesaj
    {
        /// <summary>Roller.Kullanici, Roller.Asistan veya Roller.Sistem.</summary>
        public string Rol { get; set; } = Roller.Kullanici;

        /// <summary>Mesajın metni.</summary>
        public string Icerik { get; set; } = string.Empty;

        /// <summary>Mesajın oluşturulduğu an (sadece ekranda göstermek için; modele gönderilmez).</summary>
        public DateTime Zaman { get; set; } = DateTime.Now;

        // System.Text.Json dosyadan okurken parametresiz kurucuyu kullanır.
        public Mesaj() { }

        public Mesaj(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
        }
    }
}
