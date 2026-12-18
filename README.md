# VideoCodec - WinForms Video Converter (`.NET 8`)

**Language:** English | [Türkçe](README.tr.md)

[![.NET Core Codec CI & Tests](https://github.com/yusufkayiss/video-codec/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/yusufkayiss/video-codec/actions/workflows/dotnet.yml)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![WinForms](https://img.shields.io/badge/UI-WinForms-0078D4)
![FFmpeg](https://img.shields.io/badge/FFmpeg-CLI-007808?logo=ffmpeg)

Windows desktop (**WinForms**) video converter wrapping **FFmpeg**, built with **.NET 8** (`net8.0-windows`).

## Overview

`VideoCodec` is a WinForms desktop application providing a graphical interface for video conversion and media metadata parsing (`MediaInfoParser`) via **FFmpeg**. It is currently a standalone Windows desktop app rather than a reusable class library.

## Notes & Current Limitations

- Targets `net8.0-windows` (Windows only).
- `VideoCodec.Tests` (xUnit) runs in CI (`dotnet.yml`) but currently contains minimal sanity test scaffolding rather than full unit tests.
- Planned: extract core logic to a class library, add real unit tests, switch FFmpeg calls to `ArgumentList`, verify FFmpeg downloads by hash, and upgrade to `.NET 10`.

## Getting Started

```bash
git clone https://github.com/yusufkayiss/video-codec.git
cd video-codec
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release
```
