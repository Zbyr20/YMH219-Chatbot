using System.Text.Json;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>
    /// Uygulamanın yanındaki ayarlar.json dosyasını okur. Varsa ayarlar.Local.json onu ezer
    /// (kişisel/gizli ayarlar için; bu dosya .gitignore ile repoya girmez).
    /// Dosya yoksa veya bozuksa varsayılan ayarlarla devam edilir; uygulama çökmez.
    /// </summary>
    public static class AyarServisi
    {
        private static readonly JsonSerializerOptions JsonAyarlari = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        public static UygulamaAyarlari Yukle()
        {
            string klasor = AppContext.BaseDirectory; // .exe'nin bulunduğu klasör
            UygulamaAyarlari ayarlar = Oku(Path.Combine(klasor, "ayarlar.json")) ?? new UygulamaAyarlari();

            UygulamaAyarlari? yerel = Oku(Path.Combine(klasor, "ayarlar.Local.json"));
            if (yerel != null)
                ayarlar = yerel;

            if (ayarlar.SunucuAdresi != UygulamaAyarlari.OtomatikAdres && !ayarlar.SunucuAdresi.EndsWith('/'))
                ayarlar.SunucuAdresi += "/"; // "…/v1" + "chat/completions" doğru birleşsin
            return ayarlar;
        }

        private static UygulamaAyarlari? Oku(string yol)
        {
            if (!File.Exists(yol))
                return null;
            try
            {
                return JsonSerializer.Deserialize<UygulamaAyarlari>(File.ReadAllText(yol), JsonAyarlari);
            }
            catch (Exception ex) when (ex is JsonException or IOException)
            {
                return null; // Bozuk dosya: varsayılanlarla devam
            }
        }
    }
}
