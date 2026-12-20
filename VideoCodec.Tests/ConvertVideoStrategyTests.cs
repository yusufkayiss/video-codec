using VideoCodec.Models;
using VideoCodec.Strategies;
using Xunit;

namespace VideoCodec.Tests;

public class ConvertVideoStrategyTests
{
    private readonly ConvertVideoStrategy _sut = new();

    [Fact]
    public void BuildArguments_DefaultRequest_ReturnsExpectedCommand()
    {
        var request = new VideoProcessRequest
        {
            InputVideoPath = @"C:\videos\in.mp4",
            OutputPath = @"C:\videos\out.mp4"
        };

        var args = _sut.BuildArguments(request);

        Assert.Equal(
            "-y -i \"C:\\videos\\in.mp4\" -c:v libx264 -b:v 2500k -c:a aac -b:a 128k \"C:\\videos\\out.mp4\"",
            args);
    }

    [Fact]
    public void BuildArguments_Vp9WithResolutionAndFps_IncludesFilterAndExtraArgs()
    {
        var request = new VideoProcessRequest
        {
            InputVideoPath = @"C:\videos\in.mp4",
            OutputPath = @"C:\videos\out.webm",
            SelectedVideoCodec = "VP9",
            SelectedAudioCodec = "MP3",
            VideoBitrateKbps = 4000,
            AudioBitrate = "192k",
            SelectedResolution = "1080p",
            SelectedFrameRate = "60"
        };

        var args = _sut.BuildArguments(request);

        Assert.Equal(
            "-y -i \"C:\\videos\\in.mp4\" -c:v libvpx-vp9 -b:v 4000k -c:a libmp3lame -b:a 192k -vf \"scale=1920:1080\" -r 60 -row-mt 1 \"C:\\videos\\out.webm\"",
            args);
    }
}
