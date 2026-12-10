using PharmaApp.Hardware;

namespace dotnet_pos.Tests;

public class CustomerDisplayFrameTests
{
    [Fact]
    public void BuildFrame_TwoFixedWidthAsciiLines_NonAsciiReplaced_NotGarbage()
    {
        var frame = CustomerDisplay.BuildFrame(20, "WELCOME مرحبا", "SCAN ITEM دواء");
        Assert.Equal(new byte[] { 0x1B, 0x40, 0x1B, 0x51 }, frame.Take(4).ToArray()); // ESC @ + ESC Q
        var bytes = frame.Skip(4).ToArray();
        var text = System.Text.Encoding.ASCII.GetString(bytes);

        var lines = text.Split("\r\n");
        Assert.Equal(2, lines.Length);
        Assert.All(lines, line => Assert.Equal(20, line.Length));
        Assert.All(bytes, b => Assert.True(b < 0x80)); // ASCII only
        Assert.Contains('?', text);
    }

    [Fact]
    public void BuildFrame_ClampsColumns_Truncates_NormalizesNewlines()
    {
        var frame = CustomerDisplay.BuildFrame(999, new string('x', 50) + "\r\njunk", "line2");
        var text = System.Text.Encoding.ASCII.GetString(frame.Skip(4).ToArray());
        var lines = text.Split("\r\n");

        Assert.Equal(40, lines[0].Length); // max width
        Assert.Equal(40, lines[1].Length); // padded width
        Assert.StartsWith(new string('x', 40), lines[0]);
        Assert.DoesNotContain('\n', lines[0]);
        Assert.DoesNotContain('\r', lines[0]);
    }
}
