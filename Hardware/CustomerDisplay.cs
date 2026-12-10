using System.IO.Ports;
using System.Net.Sockets;
using System.Text;

namespace PharmaApp.Hardware;

public sealed record CustomerDisplayRequest(string? Line1, string? Line2);

public sealed record CustomerDisplayResult(string Connection, bool Shown, string Line1, string Line2);

// Customer-facing line display (usually a 2x20 VFD). Transports: mock for tests, raw TCP
// to a network display, or USB-serial (virtual COM port, System.IO.Ports) for displays like
// the BIXOLON BCD series that hang off a USB-serial cable.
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
                case "serial":
                    await SendSerialAsync(settings, l1, l2, ct);
                    return new CustomerDisplayResult("serial", true, l1, l2);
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

    // BIXOLON BCD factory serial defaults: 9600 baud, 8 data bits, no parity, 1 stop bit.
    // If a display was reconfigured over its DIP switches these constants are the one place
    // to change. DTR/RTS are asserted because USB-serial dongles (PL2303 etc.) often need
    // them to drive TX; the display ignores handshaking (Handshake.None).
    private static async Task SendSerialAsync(HardwareSettings settings, string line1, string line2, CancellationToken ct)
    {
        var frame = BuildFrame(settings.CustomerDisplayColumns, line1, line2);
        var portName = settings.CustomerDisplayPortName.Trim().ToUpperInvariant();
        try
        {
            await Task.Run(() =>
            {
                using var port = new SerialPort(portName, 9600, Parity.None, 8, StopBits.One)
                {
                    Handshake = Handshake.None,
                    DtrEnable = true,
                    RtsEnable = true,
                    WriteTimeout = 2000,
                };
                port.Open();
                port.Write(frame, 0, frame.Length);
            }, ct);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            throw new HardwareException(502, $"Could not write to the customer display on {portName}: {ex.Message}");
        }
    }

    // ESC @ (initialise), ESC Q (clear display), then two fixed-width lines. ESC Q is the
    // clear command on both Epson-compatible and BIXOLON BCD displays. ASCII on purpose: VFD
    // character sets have no Arabic glyphs, so Arabic text would print as garbage rather than
    // help the customer. Non-ASCII characters are replaced by '?'.
    public static byte[] BuildFrame(int columns, string? line1, string? line2)
    {
        var width = Math.Clamp(columns, 16, 40);
        var text = Fit(line1, width) + "\r\n" + Fit(line2, width);
        var bytes = new List<byte> { 0x1B, 0x40, 0x1B, 0x51 };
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
