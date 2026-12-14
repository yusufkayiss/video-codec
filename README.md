# VideoCodec - Core Video Processing Engine (`.NET 8`)

[![.NET Core Codec CI & Tests](https://github.com/yusufkayiss/video-codec/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/yusufkayiss/video-codec/actions/workflows/dotnet.yml)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp)
![FFmpeg](https://img.shields.io/badge/FFmpeg-Engine-007808?logo=ffmpeg)
![xUnit](https://img.shields.io/badge/Tests-xUnit-5C2D91)

High-performance video encoding, decoding, and processing core library built with **.NET 8**, **FFmpeg**, and **SOLID** design principles.

---

## English

### Overview

`VideoCodec` is a decoupled, high-performance core engine designed for video encoding, decoding, and format optimization within a distributed architecture. Built with pure business logic and clean design principles, it isolates CPU-intensive media transformations from API and message broker layers.

### Video Processing Ecosystem

| Component | Repository | Role | Stack & Responsibility |
| :--- | :--- | :---: | :--- |
| **Async Video Platform** | [`video-processing`](https://github.com/yusufkayiss/video-processing) | Producer & Worker | `.NET 8`, `RabbitMQ`, `Worker Service`, `Docker Compose`<br>REST API ingestion, message queue orchestration & background worker execution. |
| **Core Codec Engine** | [`video-codec`](https://github.com/yusufkayiss/video-codec) | Core Library | `.NET 8`, `C#`, `FFmpeg`, `xUnit`, `SOLID`<br>Decoupled transcoding engine, media info parsing & multi-threaded FFmpeg execution. |

### Architecture Flow

```mermaid
graph TD
    Caller["Worker Service / Caller"] -->|"1. Pass File & Options"| Engine["VideoCodecEngine"]
    Engine -->|"2. Build FFmpeg Commands"| FFmpeg["FFmpeg Core"]
    FFmpeg -->|"3. Execute Multi-Threaded Encoding"| Output[("Output Video File")]

    style Engine fill:#143322,stroke:#22c55e,color:#fff
    style FFmpeg fill:#1e1b4b,stroke:#8b5cf6,color:#fff
    style Output fill:#161b22,stroke:#30363d,color:#e6edf3
```

### Tech Stack & Engineering Highlights

- **Framework & Language:** `.NET 8` (`C#`) with multi-threaded and asynchronous (`async/await`) core processing logic.
- **FFmpeg Integration:** Efficiently optimizes, parses metadata (`MediaInfoParser`), and converts raw or container video formats.
- **Decoupled & Extensible Design:** Completely isolated from Web APIs or message broker infrastructure; structured around SOLID principles to integrate additional codecs (e.g., `H.264`, `H.265`) cleanly.
- **Automated Unit Testing:** Verified via **xUnit** (`VideoCodec.Tests`) and automated **GitHub Actions** CI (`dotnet.yml`).

### Quick Usage Example

```csharp
using VideoCodec;

// Initialize the codec engine
var codecEngine = new VideoCodecEngine();

// Configure encoding parameters
var options = new EncodingOptions
{
    InputPath = "input.mp4",
    OutputPath = "output_compressed.mp4",
    Resolution = VideoResolution.HD_1080p,
    TargetBitrateKbps = 2500
};

// Execute processing asynchronously
var result = await codecEngine.ProcessAsync(options);

if (result.IsSuccess)
{
    Console.WriteLine($"Processing finished in {result.ElapsedTime.TotalSeconds}s");
}
```

### Getting Started & Testing

1. **Clone the Repository:**
   ```bash
   git clone [https://github.com/yusufkayiss/video-codec.git](https://github.com/yusufkayiss/video-codec.git)
   cd video-codec
   ```

2. **Restore Dependencies & Build:**
   ```bash
   dotnet restore
   dotnet build --configuration Release
   ```

3. **Run Unit Tests (`VideoCodec.Tests`):**
   ```bash
   dotnet test --configuration Release
   ```

---

## Türkçe

### Genel Bakış

`VideoCodec`, dağıtık mimariler için tasarlanmış; video dönüştürme, kodlama (`encoding/decoding`) ve format optimizasyonu işlemlerini yürüten **.NET 8** tabanlı çekirdek motor kütüphanesidir. API ve mesaj kuyruğu katmanlarından tamamen izole edilmiş saf iş mantığı ile yüksek işlemci yükü gerektiren medya dönüşümlerini yönetir.

### Video İşleme Ekosistemi

| Bileşen | GitHub Deposu | Rol | Teknoloji Yığını & Sorumluluk |
| :--- | :--- | :---: | :--- |
| **Async Video Platform** | [`video-processing`](https://github.com/yusufkayiss/video-processing) | API & Worker | `.NET 8`, `RabbitMQ`, `Worker Service`, `Docker Compose`<br>REST API üzerinden video kabulü, kuyruk orkestrasyonu ve arka plan işleyici servisi. |
| **Core Codec Engine** | [`video-codec`](https://github.com/yusufkayiss/video-codec) | Çekirdek Kütüphane | `.NET 8`, `C#`, `FFmpeg`, `xUnit`, `SOLID`<br>Bağımsız transcoding motoru, medya metadata ayrıştırma ve çok izlekli FFmpeg yürütme. |

### Mimari Akış

```mermaid
graph TD
    Caller["Worker Service / Çağıran Servis"] -->|"1. Dosya ve Parametre Gönder"| Engine["VideoCodecEngine"]
    Engine -->|"2. FFmpeg Komutlarını Oluştur"| FFmpeg["FFmpeg Motoru"]
    FFmpeg -->|"3. Çok İzlekli Kodlama"| Output[("İşlenmiş Video Dosyası")]

    style Engine fill:#143322,stroke:#22c55e,color:#fff
    style FFmpeg fill:#1e1b4b,stroke:#8b5cf6,color:#fff
    style Output fill:#161b22,stroke:#30363d,color:#e6edf3
```

### Teknolojiler & Öne Çıkan Özellikler

- **Framework ve Dil:** Çok izlekli (multi-threaded) ve asenkron (`async/await`) iş mantığına sahip `.NET 8` (`C#`) altyapısı.
- **FFmpeg Entegrasyonu:** Ham veya farklı formatlardaki video dosyalarını optimize eder, medya bilgilerini (`MediaInfoParser`) ayrıştırır ve dönüştürür.
- **Bağımsız ve Genişletilebilir Mimari:** Web API veya kuyruk altyapısından tamamen bağımsızdır; ileride yeni codec bileşenleri (`H.264`, `H.265` vb.) kolayca eklenecek şekilde SOLID prensiplerine uygun tasarlanmıştır.
- **Otomatik Birim Testleri:** **xUnit** (`VideoCodec.Tests`) test paketi ve **GitHub Actions** CI hattı (`dotnet.yml`) ile doğrulanır.

### Hızlı Kullanım Örneği

```csharp
using VideoCodec;

// Codec motorunu başlat
var codecEngine = new VideoCodecEngine();

// Kodlama parametrelerini yapılandır
var options = new EncodingOptions
{
    InputPath = "girdi.mp4",
    OutputPath = "cikti_sikistirilmis.mp4",
    Resolution = VideoResolution.HD_1080p,
    TargetBitrateKbps = 2500
};

// İşlemi asenkron olarak yürüt
var result = await codecEngine.ProcessAsync(options);

if (result.IsSuccess)
{
    Console.WriteLine($"İşlem {result.ElapsedTime.TotalSeconds} saniyede tamamlandı");
}
```

### Kurulum ve Test

1. **Depoyu Klonlayın:**
   ```bash
   git clone [https://github.com/yusufkayiss/video-codec.git](https://github.com/yusufkayiss/video-codec.git)
   cd video-codec
   ```

2. **Bağımlılıkları Yükleyin ve Derleyin:**
   ```bash
   dotnet restore
   dotnet build --configuration Release
   ```

3. **Birim Testlerini Çalıştırın (`VideoCodec.Tests`):**
   ```bash
   dotnet test --configuration Release
   ```
