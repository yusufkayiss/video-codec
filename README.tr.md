# VideoCodec - WinForms Video Dönüştürücü (`.NET 8`)

**Dil:** [English](README.md) | Türkçe

[![.NET Core Codec CI & Tests](https://github.com/yusufkayiss/video-codec/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/yusufkayiss/video-codec/actions/workflows/dotnet.yml)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![WinForms](https://img.shields.io/badge/UI-WinForms-0078D4)
![FFmpeg](https://img.shields.io/badge/FFmpeg-CLI-007808?logo=ffmpeg)

**.NET 8** (`net8.0-windows`) ve **FFmpeg** üzerine geliştirilmiş Windows masaüstü (**WinForms**) video dönüştürücü uygulaması.

## Genel Bakış

`VideoCodec`, **FFmpeg** aracılığıyla video dönüştürme ve medya metadata ayrıştırma (`MediaInfoParser`) işlemleri için arayüz sunan bir WinForms uygulamasıdır. Şu an yeniden kullanılabilir bir class library değil, bağımsız bir Windows masaüstü uygulamasıdır.

## Notlar ve Mevcut Kısıtlar

- `net8.0-windows` hedefler (yalnızca Windows).
- `VideoCodec.Tests` (xUnit) CI (`dotnet.yml`) hattına bağlıdır; ancak şu an kapsamlı birim testleri yerine temel iskelet (sanity) testi içerir.
- Planlanan: çekirdek mantığı class library'ye ayırma, gerçek birim testleri, FFmpeg çağrılarında `ArgumentList`, indirme hash doğrulaması ve `.NET 10` geçişi.

## Kurulum ve Çalıştırma

```bash
git clone https://github.com/yusufkayiss/video-codec.git
cd video-codec
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release
```
