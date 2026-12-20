using System.Diagnostics;
using System.Text.Json;

namespace Chatbot.Services
{
    /// <summary>
    /// Foundry Local her başladığında farklı bir port seçebilir (ör. 51151, sonra 61438).
    /// Bu sınıf "foundry server status -o json" komutunu çalıştırıp çıktıdaki webUrls[0] değerini okuyarak
    /// sunucunun o anki adresini bulur. Böylece kullanıcı her seferinde ayarlar.json'u düzeltmek zorunda kalmaz.
    /// Örnek çıktı: { "running": true, "state": "ready", "webUrls": [ "http://127.0.0.1:61438" ] }
    /// </summary>
    public static class FoundryKesifServisi
    {
        /// <summary>Sunucunun "…/v1/" adresini döndürür; bulunamazsa null.</summary>
        public static async Task<string?> AdresBulAsync(CancellationToken iptal = default)
        {
            try
            {
                var bilgi = new ProcessStartInfo("foundry", "server status -o json")
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true // siyah konsol penceresi açılmasın
                };
                using Process? surec = Process.Start(bilgi);
                if (surec == null)
                    return null;

                string cikti = await surec.StandardOutput.ReadToEndAsync(iptal);
                await surec.WaitForExitAsync(iptal);

                using JsonDocument belge = JsonDocument.Parse(cikti);
                if (belge.RootElement.TryGetProperty("webUrls", out JsonElement adresler) &&
                    adresler.ValueKind == JsonValueKind.Array && adresler.GetArrayLength() > 0)
                {
                    string? adres = adresler[0].GetString();
                    if (!string.IsNullOrWhiteSpace(adres))
                        return adres.TrimEnd('/') + "/v1/";
                }
                return null;
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or JsonException or InvalidOperationException)
            {
                // Win32Exception: "foundry" komutu bulunamadı (kurulu değil). JsonException: beklenmeyen çıktı.
                return null;
            }
        }
    }
}
