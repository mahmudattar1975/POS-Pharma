using System.Net.Sockets;
using System.Text;

namespace PharmaApp.Hardware;

public sealed record CustomerDisplayRequest(string? Line1, string? Line2);

public sealed record CustomerDisplayResult(string Connection, bool Shown, string Line1, string Line2);

// Customer-facing line display (usually a 2x20 VFD). Same transport split as the drawer: a raw
// TCP socket to a network display now; serial needs the System.IO.Ports package and is not
// offered until that driver exists.
public sealed class CustomerDisplay
{
    private readonly ILogger<CustomerDisplay> _logger;
    // One display, one writer: a total and a "thank you" must not interleave half-frames.
    private readonly SemaphoreSlim _gate = new(1, 1);

    public CustomerDisplay(ILogger<CustomerDisplay> logger)
    {
        _logger = logger;
    }

    public async Task<CustomerDisplayResult> ShowAsync(
        HardwareSettings settings,
        string? line1,
        string? line2,
        CancellationToken ct)
    {
        await _gate.WaitAsync(ct);
        try
        {
            var l1 = line1 ?? string.Empty;
            var l2 = line2 ?? string.Empty;
            switch (settings.CustomerDisplayConnection)
            {
                case "mock":
                    _logger.LogInformation("Mock customer display: [{Line1}] / [{Line2}]", l1, l2);
                    return new CustomerDisplayResult("mock", true, l1, l2);
                case "tcp":
                    await SendTcpAsync(settings, l1, l2, ct);
                    return new CustomerDisplayResult("tcp", true, l1, l2);
                default:
                    throw new HardwareException(400, "The customer display is disabled in Settings > Hardware.");
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    private static async Task SendTcpAsync(HardwareSettings settings, string line1, string line2, CancellationToken ct)
    {
        var frame = BuildFrame(settings.CustomerDisplayColumns, line1, line2);
        using var client = new TcpClient();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        await client.ConnectAsync(settings.CustomerDisplayAddress, settings.CustomerDisplayPort, timeout.Token);
        await using var stream = client.GetStream();
        await stream.WriteAsync(frame, timeout.Token);
    }

    // ESC @ (initialise), CLR (0x0C), then two fixed-width lines. ASCII on purpose: VFD character
    // sets have no Arabic glyphs, so Arabic text would print as garbage rather than help the
    // customer. Non-ASCII characters are replaced by '?'.
    public static byte[] BuildFrame(int columns, string? line1, string? line2)
    {
        var width = Math.Clamp(columns, 16, 40);
        var text = Fit(line1, width) + "\r\n" + Fit(line2, width);
        var bytes = new List<byte> { 0x1B, 0x40, 0x0C };
        bytes.AddRange(Encoding.ASCII.GetBytes(text));
        return bytes.ToArray();
    }

    private static string Fit(string? value, int width)
    {
        var text = (value ?? string.Empty).Replace('\r', ' ').Replace('\n', ' ');
        if (text.Length > width) text = text[..width];
        return text.PadRight(width);
    }
}
