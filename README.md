# YMH219-Chatbot: Yerel LLM ile Sohbet Botu

Nesne Tabanlı Programlama (YMH 219) dersi Ek Ödev 9 kapsamında geliştirilmiş bir Windows Forms uygulamasıdır. Kullanıcı mesajını yazar, uygulama mesajı **konuşma geçmişiyle birlikte** bilgisayarda yerel çalışan bir büyük dil modeline (**Qwen3, Microsoft Foundry Local üzerinden**) gönderir ve botun cevabını ekranda gösterir. Geçmiş her istekte gönderildiği için bot önceki mesajları hatırlar. İstek sürerken arayüz donmaz.

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Uygulama dili ve çatısı |
| Windows Forms | Masaüstü arayüz |
| `HttpClient` | Model sunucusuna HTTP POST / GET isteği |
| `async` / `await`, `CancellationToken` | Arayüzü bloklamadan beklemek, isteği iptal etmek |
| `System.Text.Json` | İstek gövdesini JSON'a çevirmek, cevabı çözmek, geçmişi ve ayarları dosyadan okumak |
| [Microsoft Foundry Local](https://github.com/microsoft/Foundry-Local) | Qwen3 modelini bilgisayarda yerel ve ücretsiz çalıştıran araç |

Ek bir **NuGet paketi kullanılmamıştır**; hepsi .NET'in içinde gelir.

### Model tercihi: neden yerel (Foundry Local + Qwen3)?

Yerel model seçildi çünkü ücretsizdir, internet ve **API anahtarı gerektirmez**; repoya gizli bir anahtar yüklenme riski yoktur ve konuşmalar bilgisayardan dışarı çıkmaz. Foundry Local, **OpenAI uyumlu** bir API sunar. Uygulama bu standart biçimi kullandığı için aynı kod LM Studio, llama.cpp veya bir bulut API ile de çalışır; sadece `ayarlar.json` değişir.

```
POST http://127.0.0.1:<port>/v1/chat/completions
{
  "model": "qwen3-4b",
  "messages": [
    { "role": "system",    "content": "Sen bir ders asistanısın..." },
    { "role": "user",      "content": "Merhaba, adım Zübeyir." },
    { "role": "assistant", "content": "Merhaba Zübeyir! Nasıl yardımcı olabilirim?" },
    { "role": "user",      "content": "Adım neydi?" }
  ],
  "stream": false
}
```

Cevap (kısaltılmış):

```json
{ "model": "qwen3-4b", "choices": [ { "index": 0, "message": { "role": "assistant", "content": "Adın Zübeyir." }, "finish_reason": "stop" } ] }
```

Qwen3 cevabın başına `<think>...</think>` içinde düşünce metni ekler. Uygulama talimata `/no_think` ekleyerek bu bölümü kısaltır (cevap yaklaşık 10 kat hızlanır) ve kalan etiketleri ayıklar. `ayarlar.json`'da `"DusunmeyiKapat": false` yapılırsa model yine düşünür ama düşünce metni ekranda gösterilmez.

## Kurulum ve Çalıştırma

1. **Foundry Local'ı kurun:** `winget install Microsoft.FoundryLocal`
2. **Sunucuyu başlatıp modeli yükleyin** (komut satırında):
   ```
   foundry server start
   foundry model load qwen3-4b
   ```
   Sunucunun durumunu ve adresini görmek için: `foundry server status`
3. Foundry Local her başladığında farklı bir port seçebilir. `Chatbot/ayarlar.json` içinde `"SunucuAdresi": "otomatik"` olduğu için uygulama adresi `foundry server status -o json` komutuyla kendisi bulur. Başka bir sunucu (ör. LM Studio) kullanacaksanız adresini buraya yazın.
4. Visual Studio 2026'yı **".NET masaüstü geliştirme"** iş yüküyle kurun (.NET 10 SDK gerekir).
5. Repoyu klonlayın:
   ```
   git clone https://github.com/Zbyr20/YMH219-Chatbot.git
   ```
6. `YMH219-Chatbot.sln` dosyasını Visual Studio ile açın ve **F5** ile çalıştırın. (Komut satırından: `dotnet run --project Chatbot`)

## Temel Özellikler

- Mesaj yazıp **Enter** (veya Gönder) ile gönderme, **Shift+Enter** ile yeni satır
- **Konuşma geçmişi / bağlam:** her istekte önceki mesajlar da gönderilir, bot konuşmayı hatırlar (en fazla son 30 mesaj)
- Asenkron istek: cevap beklenirken form donmaz, ilerleme çubuğu döner, butonlar kilitlenir
- **İptal** butonu ile uzun süren isteği durdurma
- Hata yönetimi: model sunucusu kapalı, model yüklü değil, zaman aşımı, geçersiz cevap ve bozuk dosya durumlarında anlaşılır mesaj; uygulama kapanmaz, başarısız mesaj kutuya geri konur
- Sohbet mantığı `ChatServisi` sınıfında kapsüllenmiştir; form ona `IChatServisi` arayüzü üzerinden ulaşır

### İsteğe bağlı geliştirmelerin hepsi yapıldı

- **Bota rol verme:** Ders asistanı / Genel asistan / Kısa ve öz / Rolsüz (sistem talimatı)
- **Model seçme:** sunucudaki modeller `GET /v1/models` ile listelenir, ↻ ile yenilenir
- **Geçmişi dosyaya kaydetme / okuma:** Kaydet / Aç butonları (`.json`)
- **Geçmişi temizleme:** Temizle butonu veya `/temizle` komutu (ayrıca `/gecmis`, `/yardim`)

## Proje Yapısı

```
Chatbot/
├── Models/
│   ├── Roller.cs              # "system", "user", "assistant" sabitleri
│   ├── Mesaj.cs               # Geçmişteki tek mesaj (dosyaya da bu kaydedilir)
│   ├── ApiModelleri.cs        # OpenAI uyumlu istek/cevap JSON'unun C# karşılıkları (DTO)
│   ├── UygulamaAyarlari.cs    # ayarlar.json'un C# karşılığı
│   └── RolSablonu.cs          # Hazır sistem talimatları
├── Services/
│   ├── IChatServisi.cs        # Sohbet sözleşmesi (interface)
│   ├── ChatServisi.cs         # HttpClient ile model çağrısı + geçmiş yönetimi
│   ├── AyarServisi.cs         # ayarlar.json'u okur
│   ├── FoundryKesifServisi.cs # Foundry Local'ın o anki portunu bulur
│   ├── ChatHatasiException.cs # Kullanıcıya gösterilecek tek hata türü
│   └── GecmisDosyaServisi.cs  # Geçmişi JSON dosyasına yazma/okuma
├── ayarlar.json               # Sunucu adresi, model, zaman aşımı
├── AnaForm.cs                 # Arayüz olayları
├── AnaForm.Designer.cs        # Arayüz kontrolleri
└── Program.cs
```

**Tasarım fikri:** Form sadece arayüzle ilgilenir. Modelle konuşma işi `ChatServisi` sınıfında kapsüllenmiştir. Servis teknik hataları (`HttpRequestException`, `JsonException`, zaman aşımı) yakalayıp tek bir `ChatHatasiException` türüne çevirir. Başarısız istekte kullanıcının mesajı geçmişten geri alınır ki bağlam bozulmasın.

## Ekran Görüntüleri

**Bağlamı koruyan bir sohbet**

![Sohbet ekranı](docs/ekran-goruntuleri/sohbet.png)

**Model sunucusu kapalıyken hata mesajı**

![Hata mesajı](docs/ekran-goruntuleri/hata-mesaji.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Foundry Local sunucusunun açık ve modelin yüklü olması gerekir (`foundry model load qwen3-4b`); yüklü değilse uygulama bunu söyler.
- Hız bilgisayarın donanımına bağlıdır; ilk mesajda model belleğe yüklendiği için cevap gecikebilir.
- Cevap tek parça gelir (`"stream": false`); kelime kelime akış (streaming) yoktur.
- Qwen3 "düşünen" bir model olduğu için cevaplar birkaç saniye sürebilir; küçük modeller (4B) Türkçede zaman zaman hatalı veya uydurma cevap verebilir.
- Bağlam en fazla son 30 mesajla sınırlıdır; daha eski mesajlar modele gönderilmez.
- Bulut tabanlı bir API kullanılırsa anahtar koda veya `ayarlar.json`'a yazılmamalı; `ayarlar.Local.json` dosyasına yazılır ve bu dosya `.gitignore` ile repodan hariç tutulur.
- İleride eklenebilecekler: akışlı (streaming) cevap, Markdown biçimlendirme, modeli uygulamadan otomatik yükleme.

## Öğrenci Bilgileri

- **Ad Soyad:** _Adınızı yazın_
- **Öğrenci No:** _Numaranızı yazın_
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
