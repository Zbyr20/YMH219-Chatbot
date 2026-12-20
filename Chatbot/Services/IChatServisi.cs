using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>
    /// Sohbet servisinin "sözleşmesi". Form sadece bu arayüzü tanır.
    /// Yarın tamamen farklı bir API (ör. Gemini'nin kendi biçimi) kullanmak istersek yeni bir sınıf yazıp
    /// bu arayüzü uygulatmamız yeterli olur; formda tek satır değişmez.
    /// </summary>
    public interface IChatServisi : IDisposable
    {
        /// <summary>Kullanılacak modelin adı (ör. "llama3.2").</summary>
        string Model { get; set; }

        /// <summary>Bota verilen rol/talimat. Boşsa sistem mesajı gönderilmez.</summary>
        string SistemTalimati { get; set; }

        /// <summary>Şimdiye kadarki konuşma (kullanıcı + bot mesajları). Dışarıdan sadece okunabilir.</summary>
        IReadOnlyList<Mesaj> Gecmis { get; }

        /// <summary>Kullanıcı mesajını geçmişle birlikte modele gönderir, cevabı geçmişe ekleyip döndürür.</summary>
        Task<string> GonderAsync(string kullaniciMesaji, CancellationToken iptal = default);

        /// <summary>Bilgisayarda yüklü modellerin adlarını getirir.</summary>
        Task<IReadOnlyList<string>> ModelleriGetirAsync(CancellationToken iptal = default);

        /// <summary>Konuşma geçmişini siler; bot önceki mesajları "unutur".</summary>
        void GecmisiTemizle();

        /// <summary>Dosyadan okunan eski bir konuşmayı geçmiş olarak yükler.</summary>
        void GecmisiYukle(IEnumerable<Mesaj> mesajlar);
    }
}
