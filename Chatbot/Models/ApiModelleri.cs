using System.Text.Json.Serialization;

namespace Chatbot.Models
{
    // Bu dosyadaki tipler DTO'dur (Data Transfer Object): sadece dil modeli sunucusuyla konuşurken
    // JSON <-> C# dönüşümü için vardır, içlerinde iş mantığı yoktur.
    // Biçim "OpenAI uyumlu" Chat Completions biçimidir. Foundry Local, LM Studio, llama.cpp, vLLM
    // ve OpenAI'nin kendisi aynı biçimi konuşur; bu yüzden sunucu değişse de bu sınıflar değişmez.
    // [JsonPropertyName] C#'taki Türkçe/PascalCase adı, JSON'daki küçük harfli İngilizce adla eşler.

    /// <summary>API'ye giden ve API'den gelen tek mesaj: { "role": "user", "content": "Merhaba" }</summary>
    public record ApiMesaj(
        [property: JsonPropertyName("role")] string Rol,
        [property: JsonPropertyName("content")] string Icerik);

    /// <summary>
    /// POST /v1/chat/completions isteğinin gövdesi.
    /// { "model": "qwen3-4b", "messages": [ ... ], "stream": false }
    /// </summary>
    public record SohbetIstegi(
        [property: JsonPropertyName("model")] string Model,
        [property: JsonPropertyName("messages")] List<ApiMesaj> Mesajlar,
        [property: JsonPropertyName("stream")] bool Akis);

    /// <summary>
    /// POST /v1/chat/completions cevabı (stream=false iken tek parça gelir).
    /// { "id": "...", "model": "...", "choices": [ { "index": 0, "message": { "role": "assistant", "content": "..." },
    ///   "finish_reason": "stop" } ], "usage": { ... } }
    /// İhtiyacımız olmayan alanları (id, usage...) yazmıyoruz; JSON çözücü onları yok sayar.
    /// </summary>
    public class SohbetCevabi
    {
        [JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>Model birden fazla alternatif üretebilir; biz her zaman ilkini (index 0) kullanırız.</summary>
        [JsonPropertyName("choices")]
        public List<CevapSecenegi> Secenekler { get; set; } = new();
    }

    public class CevapSecenegi
    {
        [JsonPropertyName("message")]
        public ApiMesaj? Mesaj { get; set; }

        /// <summary>"stop" = normal bitti, "length" = azami uzunluğa takıldı.</summary>
        [JsonPropertyName("finish_reason")]
        public string? BitisSebebi { get; set; }
    }

    /// <summary>GET /v1/models cevabı: sunucuda kullanılabilir modellerin listesi. { "data": [ { "id": "..." } ] }</summary>
    public class ModelListesi
    {
        [JsonPropertyName("data")]
        public List<ModelBilgisi> Modeller { get; set; } = new();
    }

    public class ModelBilgisi
    {
        [JsonPropertyName("id")]
        public string Ad { get; set; } = string.Empty;
    }
}
