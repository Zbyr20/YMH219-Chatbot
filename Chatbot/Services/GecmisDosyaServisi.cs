using System.Text.Encodings.Web;
using System.Text.Json;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>
    /// Sohbet geçmişini JSON dosyasına yazar ve geri okur (isteğe bağlı geliştirme).
    /// Durum (alan) tutmadığı için static bir yardımcı sınıf olarak yazıldı.
    /// </summary>
    public static class GecmisDosyaServisi
    {
        private static readonly JsonSerializerOptions JsonAyarlari = new()
        {
            WriteIndented = true, // Dosya insan tarafından okunabilir olsun
            // Türkçe karakterler \u011f gibi kaçış dizilerine çevrilmesin, dosyada "ğ" olarak görünsün
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static async Task KaydetAsync(string dosyaYolu, IEnumerable<Mesaj> mesajlar)
        {
            // await using: dosya işimiz bitince (hata olsa bile) kapanır.
            await using FileStream akis = File.Create(dosyaYolu);
            await JsonSerializer.SerializeAsync(akis, mesajlar.ToList(), JsonAyarlari);
        }

        /// <summary>Dosyayı okur. Dosya bozuksa JsonException fırlatır; onu çağıran (form) yakalar.</summary>
        public static async Task<List<Mesaj>> YukleAsync(string dosyaYolu)
        {
            await using FileStream akis = File.OpenRead(dosyaYolu);
            var mesajlar = await JsonSerializer.DeserializeAsync<List<Mesaj>>(akis, JsonAyarlari);
            return mesajlar ?? new List<Mesaj>();
        }
    }
}
