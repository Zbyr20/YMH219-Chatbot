namespace Chatbot.Models
{
    /// <summary>
    /// Bota verilebilecek hazır "sistem talimatları" (isteğe bağlı geliştirme: bota rol verme).
    /// ComboBox bir nesneyi listelerken ToString() sonucunu gösterir; record'da bunu Ad döndürecek şekilde eziyoruz.
    /// </summary>
    public record RolSablonu(string Ad, string Talimat)
    {
        public override string ToString() => Ad;

        public static IReadOnlyList<RolSablonu> Hepsi { get; } = new List<RolSablonu>
        {
            new("Ders asistanı (NTP / C#)",
                "Sen Nesne Tabanlı Programlama dersini alan bir üniversite öğrencisine yardım eden bir ders asistanısın. " +
                "C# ve .NET konularını Türkçe, adım adım ve kısa kod örnekleriyle açıkla. " +
                "Ödevin tamamını yazmak yerine öğrencinin mantığı anlamasına yardım et."),
            new("Genel asistan",
                "Sen yardımsever bir asistansın. Her zaman Türkçe cevap ver."),
            new("Kısa ve öz",
                "Her soruya en fazla üç cümleyle, Türkçe ve net cevap ver."),
            new("Rolsüz (talimat yok)", string.Empty)
        };
    }
}
