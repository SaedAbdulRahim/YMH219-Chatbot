# 🤖 YMH219 - LLM ile Sohbet Botu (Chatbot)

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![Ollama / OpenAI-Compatible](https://img.shields.io/badge/LLM%20API-Ollama%20%2F%20REST%20JSON-00A4EF?style=for-the-badge)

**Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında geliştirilmiş; yerel olarak çalışan **Ollama** servisine (veya isteğe bağlı **OpenAI uyumlu** bulut API'lere) `HttpClient` ile **asenkron (`async/await`)** POST istekleri gönderen, JSON gövde ve yanıtlarını `System.Text.Json` ile çözümleyen, konuşma geçmişini bellekte tutarak çok turlu **bağlam yönetimini** sağlayan ve sohbet mantığını ayrı bir servis katmanında kapsülleyen C# Windows Forms masaüstü uygulamasıdır.

---

## 🛠️ Kullanılan Teknoloji ve NuGet Paketleri

| Kategori | Teknoloji / Kütüphane |
| :--- | :--- |
| **Programlama Dili** | C# |
| **Platform & Çerçeve** | .NET 10.0 (`net10.0-windows` — Windows Forms) |
| **Web API İletişimi** | `System.Net.Http.HttpClient` (`async/await`, `CancellationToken`, yapılandırılabilir zaman aşımı) |
| **JSON Serileştirme / Çözümleme** | `System.Text.Json` (`JsonSerializer`, `JsonDocument`, `[JsonPropertyName]`) |
| **Tercih Edilen LLM Servisi** | **Ollama** (Yerel ve ücretsiz — varsayılan `http://localhost:11434/api/chat` ve `/api/tags`) |
| **Alternatif Bulut Desteği** | **OpenAI-Uyumlu Chat Completions API** (Bearer Token ile; anahtar kaynak kodda tutulmaz) |
| **Dosya İşlemleri** | `System.IO` (UTF-8 BOM destekli `.json` kaydetme/yükleme ve `.txt` dışa aktarma) |
| **Harici NuGet Paketi** | Gerekmemektedir (Tamamen yerleşik .NET kütüphaneleri kullanılmıştır) |

---

## 🧱 Nesne Tabanlı Sınıf Tasarımı

| Sınıf / Arayüz | Sorumluluk |
| :--- | :--- |
| `IChatServisi` | Sohbet gönderimi ve model listeleme sözleşmesini soyutlayan servis arayüzü. |
| `ChatServisi` | `HttpClient` ile Ollama ve OpenAI uyumlu API'lere asenkron istek gönderir; sistem talimatı + konuşma geçmişi + yeni mesajı birleştirir ve ağ/zaman aşımı/HTTP hatalarını yakalar. |
| `ChatHatasiException` | Bağlantı kopması, zaman aşımı, geçersiz API anahtarı veya hatalı JSON yanıtlarını kullanıcı dostu Türkçe mesajlarla taşıyan özel istisna sınıfı. |
| `SohbetGecmisiYoneticisi` | Oturum boyunca konuşma geçmişini `List<SohbetMesaji>` koleksiyonunda yönetir; `.json` kaydetme/yükleme ve `.txt` dışa aktarma işlemlerini yürütür. |
| `LlmAyarlari` / `LlmSaglayiciTuru` | Sağlayıcı türü, API adresi, seçili model, sistem talimatı ve hazır model listelerini kapsüller. |
| `RolSablonu` | Bota atanabilecek hazır sistem talimatı rollerini (`YMH219 Ders Asistanı`, `Genel Asistan`, `C# Kod İnceleyici`, `Özel Rol`) tanımlar. |
| `SohbetMesaji` / `SohbetYaniti` | Tek bir sohbet iletisini (rol, içerik, zaman damgası, model) ve yanıt ölçüm bilgilerini (süre, model) taşır. |
| `ApiDtoModelleri` | Ollama (`/api/chat`, `/api/tags`) ve OpenAI uyumlu (`/chat/completions`) uç noktaları için güçlü tipli JSON DTO sınıflarını içerir. |
| `AyarYukleyici` | İsteğe bağlı yerel `appsettings.Local.json` ve ortam değişkenlerinden (`OLLAMA_HOST`, `LLM_API_KEY` vb.) ayarları güvenli biçimde okur. |
| `MainForm` | Sağlayıcı/model/rol seçimini, asenkron mesajlaşma akışını, bağlam sayacını, iptal mekanizmasını ve hata bandını koordine eder. |

---

## ✨ Uygulamanın Temel Özellikleri

- **Çok Turlu Bağlam Yönetimi:** Gönderilen her yeni mesajda önceki kullanıcı ve asistan mesajları (`messages` dizisi) ile sistem talimatı modele iletilir; böylece bot konuşmanın devamındaki sorularda önceki yanıtları hatırlar.
- **Arayüzü Bloklamayan Asenkron İletişim:** `async/await` ve `CancellationTokenSource` kullanımı sayesinde yanıt beklenirken pencere donmaz; kullanıcı isterse **`İptal`** butonuyla devam eden isteği durdurabilir.
- **Sağlayıcı ve Model Seçimi:** Varsayılan olarak yerel **Ollama** seçilidir; **`Yenile`** butonu `/api/tags` uç noktasından bilgisayarda yüklü modelleri dinamik olarak çeker. İstenirse bulut tabanlı OpenAI uyumlu bir uç noktaya da geçiş yapılabilir.
- **Bot Rolü / Sistem Talimatı:** Hazır rol şablonları (`YMH219 Ders Asistanı`, `Genel Asistan`, `C# Kod İnceleyici`, `Özel Rol`) veya serbest düzenlenebilir sistem talimatı ile botun yanıt tarzı yönlendirilir.
- **Sohbet Geçmişini Kaydetme, Yükleme ve Temizleme:** Konuşmalar `.json` formatında kaydedilip sonradan yüklenebilir, `.txt` olarak dışa aktarılabilir ve **`Geçmişi Temizle`** butonu ya da `/temizle` komutuyla sıfırlanabilir.
- **Güvenli Hata Yönetimi:** Servis kapalıyken, adres hatalıyken veya zaman aşımı oluştuğunda uygulama çökmez; üst kısımda kapatılabilir uyarı bandı ve alt durum çubuğunda anlaşılır Türkçe hata mesajı gösterilir, kullanıcının yazdığı metin kaybolmaz.

---

## 🚀 Kurulum ve Çalıştırma Adımları

### 1. Depoyu Klonlayın
```bash
git clone https://github.com/SaedAbdulRahim/YMH219-Chatbot.git
cd YMH219-Chatbot
```

### 2. Yerel LLM Servisini (Ollama) Hazırlayın *(Tercih Edilen Yöntem)*
1. Bilgisayarınıza [Ollama](https://ollama.com/) kurup çalıştırın (varsayılan adres: `http://localhost:11434`).
2. İstediğiniz ücretsiz modeli indirin:
   ```bash
   ollama pull llama3.2
   ```
> **Not (Bulut API Kullanımı):** Yerel Ollama yerine OpenAI uyumlu bir bulut servisi kullanacaksanız API anahtarınızı kaynak koda yazmayın. Anahtarı doğrudan uygulama arayüzündeki maskeli **API Anahtarı** kutusuna girebilir, `LLM_API_KEY` ortam değişkeninde tanımlayabilir veya `appsettings.example.json` dosyasını `.gitignore` kapsamındaki `appsettings.Local.json` adıyla kopyalayarak yerel olarak kullanabilirsiniz.

### 3. Uygulamayı Derleyin ve Çalıştırın
- **Visual Studio:** `YMH219-Chatbot.sln` dosyasını açıp **`F5`** tuşuna basın.
- **Terminal (.NET CLI):**
  ```bash
  dotnet run --project YMH219Chatbot/YMH219Chatbot.csproj
  ```

---

## 📸 Ekran Görüntüleri

### 1. Çok Turlu Bağlamlı Sohbet, Rol Seçimi ve Model Listesi
![Başarılı Çok Turlu Sohbet Ekranı](docs/screenshot-1-sohbet.png)

### 2. Servise Erişilemediğinde Güvenli Hata Yönetimi
![Servis Erişim Hatası Ekranı](docs/screenshot-2-hata.png)

---

## 🔒 Bilinen Sınırlamalar ve Geliştirme Notları

- **API Anahtarı ve Repo Güvenliği:** Kaynak kodda herhangi bir API anahtarı bulunmamaktadır. `bin/`, `obj/`, `.vs/`, `.env`, `appsettings.Local.json` ve `*.secrets.json` dosyaları `.gitignore` ile hariç tutulmuştur.
- **Ollama / İnternet Gereksinimi:** Yerel kullanımda Ollama servisinin arka planda çalışıyor olması ve seçilen modelin indirilmiş olması gerekir; aksi hâlde uygulama bilgilendirici hata mesajı gösterir.
- **Gelecek Geliştirmeler:** İlerleyen sürümlerde `stream: true` desteği ile kelime kelime akışlı (streaming) yanıt gösterimi ve Markdown kod bloğu renklendirmesi eklenebilir.

---

## 👤 Öğrenci Bilgileri

- **Ad Soyad:** Saed Abdul Rahim
- **Öğrenci Numarası:** 260541332
