using VideoCodec.Services;
using Xunit;

namespace VideoCodec.Tests;

public class FfmpegServiceProgressTests
{
    [Theory]
    [InlineData("frame= 1200 fps= 60 q=28.0 size= 1024kB time=00:00:50.00 bitrate= 167.8kbits/s speed=1.5x", 50)]
    [InlineData("frame= 2400 fps= 60 q=28.0 size= 2048kB time=00:02:00.00 bitrate= 167.8kbits/s speed=1.5x", 100)]
    public void UpdateProgress_ValidTimeLog_ReportsClampedPercentage(string logLine, int expectedPercent)
    {
        int? reported = null;

        FfmpegService.UpdateProgress(TimeSpan.FromSeconds(100), logLine, p => reported = p);

        Assert.Equal(expectedPercent, reported);
    }

    [Fact]
    public void UpdateProgress_LineWithoutTime_DoesNotInvokeCallback()
    {
        var called = false;

        FfmpegService.UpdateProgress(TimeSpan.FromSeconds(100), "Press [q] to stop, [?] for help", _ => called = true);

        Assert.False(called);
    }

    [Fact]
    public void UpdateProgress_ZeroTotalDuration_DoesNotInvokeCallback()
    {
        var called = false;

        FfmpegService.UpdateProgress(TimeSpan.Zero, "time=00:00:10.00", _ => called = true);

        Assert.False(called);
    }
}
