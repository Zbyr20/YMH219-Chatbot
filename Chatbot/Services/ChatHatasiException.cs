namespace Chatbot.Services
{
    /// <summary>
    /// Sohbet servisinde oluşan ve kullanıcıya gösterilebilecek her hata bu türe çevrilir.
    /// Böylece form; HttpRequestException, JsonException, zaman aşımı gibi teknik ayrıntıları bilmek zorunda kalmaz,
    /// tek bir catch bloğuyla anlaşılır bir mesaj gösterir.
    /// </summary>
    public class ChatHatasiException : Exception
    {
        public ChatHatasiException(string mesaj) : base(mesaj) { }

        // inner: asıl teknik hata. Kaybolmasın diye saklıyoruz (hata ayıklarken işe yarar).
        public ChatHatasiException(string mesaj, Exception inner) : base(mesaj, inner) { }
    }
}
