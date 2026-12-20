using VideoCodec.Services;
using Xunit;

namespace VideoCodec.Tests;

public class MediaInfoParserTests
{
    [Fact]
    public void Parse_ValidFfmpegOutput_ExtractsAllMetadata()
    {
        const string sampleOutput = """
            Input #0, mov,mp4,m4a,3gp,3g2,mj2, from 'sample.mp4':
              Duration: 00:02:15.50, start: 0.000000, bitrate: 2400 kb/s
              Stream #0:0[0x1](und): Video: h264 (High) (avc1 / 0x31637661), yuv420p(progressive), 1920x1080 [SAR 1:1 DAR 16:9], 2200 kb/s, 29.97 fps, 29.97 tbr
              Stream #0:1[0x2](und): Audio: aac (LC) (mp4a / 0x6134706D), 48000 Hz, stereo, fltp, 192 kb/s
            """;

        var result = MediaInfoParser.Parse(sampleOutput);

        Assert.Equal("00:02:15.50", result.DurationText);
        Assert.Equal(new TimeSpan(0, 0, 2, 15, 500), result.Duration);
        Assert.Equal("1920x1080", result.Resolution);
        Assert.Equal("h264 (High) (avc1 / 0x31637661)", result.VideoCodec);
        Assert.Equal("aac (LC) (mp4a / 0x6134706D)", result.AudioCodec);
        Assert.Equal("29.97", result.FrameRate);
    }

    [Fact]
    public void Parse_EmptyOutput_ReturnsDefaults()
    {
        var result = MediaInfoParser.Parse(string.Empty);

        Assert.Equal("N/A", result.DurationText);
        Assert.Equal(TimeSpan.Zero, result.Duration);
        Assert.Equal("N/A", result.Resolution);
        Assert.Equal("N/A", result.VideoCodec);
        Assert.Equal("N/A", result.AudioCodec);
        Assert.Equal("N/A", result.FrameRate);
    }
}
