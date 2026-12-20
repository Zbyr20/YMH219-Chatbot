namespace Chatbot.Models
{
    /// <summary>
    /// Bir sohbet mesajının "kimden" geldiğini belirten sabitler.
    /// Değerler OpenAI uyumlu tüm sohbet API'lerinin (Foundry Local, LM Studio, OpenAI...) beklediği İngilizce kelimelerdir.
    /// Kodun her yerinde "user" yazmak yerine Roller.Kullanici yazarak yazım hatalarını önleriz.
    /// </summary>
    public static class Roller
    {
        /// <summary>Botun nasıl davranacağını söyleyen gizli talimat (ör. "Sen bir ders asistanısın").</summary>
        public const string Sistem = "system";

        /// <summary>Kullanıcının yazdığı mesaj.</summary>
        public const string Kullanici = "user";

        /// <summary>Modelin (botun) verdiği cevap.</summary>
        public const string Asistan = "assistant";
    }
}
