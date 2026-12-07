using System.ComponentModel;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace PharmaApp.Hardware;

public sealed record DrawerResult(string Connection, bool Opened, string Message);

// Physical cash drawer. The common wiring is the receipt printer's RJ11 kick line (ESC/POS
// "ESC p m t1 t2"); a standalone USB relay is a different driver and is reported as not installed
// rather than silently pretending the drawer opened.
public sealed class CashDrawer
{
    private readonly ILogger<CashDrawer> _logger;
    // Hardware ports are exclusive: two simultaneous pulses must not interleave bytes.
    private readonly SemaphoreSlim _gate = new(1, 1);

    public CashDrawer(ILogger<CashDrawer> logger)
    {
        _logger = logger;
    }

    public async Task<DrawerResult> OpenAsync(HardwareSettings settings, CancellationToken ct)
    {
        await _gate.WaitAsync(ct);
        try
        {
            switch (settings.DrawerConnection)
            {
                case "mock":
                    _logger.LogInformation("Mock cash drawer opened.");
                    return new DrawerResult("mock", true, "Mock cash drawer opened.");
                case "printer":
                    await KickPrinterAsync(settings.DrawerPrinter, settings.DrawerPin, ct);
                    return new DrawerResult("printer", true, "Drawer kick sent to the receipt printer.");
                case "relay":
                    throw new HardwareException(501, "USB relay support is not installed on this service.");
                default:
                    throw new HardwareException(400, "The cash drawer is disabled in Settings > Hardware.");
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task KickPrinterAsync(string target, int pin, CancellationToken ct)
    {
        var name = (target ?? string.Empty).Trim();
        if (name.Length == 0) throw new HardwareException(400, "The receipt printer name is not configured.");

        // ESC @ (reset) then ESC p m t1 t2 (kick pin m, pulse 25 x 250 ms).
        var frame = new byte[] { 0x1B, 0x40, 0x1B, 0x70, (byte)(pin == 1 ? 1 : 0), 25, 250 };

        // "host:port" addresses a network printer's raw port; anything else is a Windows queue name.
        var colon = name.LastIndexOf(':');
        if (colon > 0
            && int.TryParse(name[(colon + 1)..], out var port)
            && port is > 0 and <= 65535
            && !name.StartsWith(@"\\", StringComparison.Ordinal))
        {
            await SendTcpAsync(name[..colon], port, frame, ct);
            return;
        }

        if (!OperatingSystem.IsWindows())
            throw new HardwareException(501, "Raw printer output requires Windows.");

        SendToWindowsPrinter(name, frame);
    }

    private static async Task SendTcpAsync(string host, int port, byte[] data, CancellationToken ct)
    {
        using var client = new TcpClient();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        await client.ConnectAsync(host, port, timeout.Token);
        await using var stream = client.GetStream();
        await stream.WriteAsync(data, timeout.Token);
    }

    // Raw bytes through the Windows spooler: the only way to deliver the ESC/POS kick without a
    // vendor SDK. Synchronous by nature (winspool has no async API), so checkout calls it quickly.
    private static void SendToWindowsPrinter(string printer, byte[] data)
    {
        if (!OpenPrinter(printer, out var handle, IntPtr.Zero))
            throw new HardwareException(500, $"Cannot open printer '{printer}' ({Marshal.GetLastWin32Error()}).");

        try
        {
            var doc = new DocInfo1 { DocName = "Cash drawer kick", DataType = "RAW" };
            if (!StartDocPrinter(handle, 1, ref doc))
                throw new HardwareException(500, $"Cannot start a print job on '{printer}' ({Marshal.GetLastWin32Error()}).");
            try
            {
                if (!StartPagePrinter(handle))
                    throw new HardwareException(500, $"Cannot start a page on '{printer}' ({Marshal.GetLastWin32Error()}).");
                try
                {
                    var buffer = Marshal.AllocHGlobal(data.Length);
                    try
                    {
                        Marshal.Copy(data, 0, buffer, data.Length);
                        if (!WritePrinter(handle, buffer, data.Length, out var written) || written != data.Length)
                            throw new HardwareException(500, $"The printer '{printer}' did not accept the drawer command.");
                    }
                    finally
                    {
                        Marshal.FreeHGlobal(buffer);
                    }
                }
                finally
                {
                    EndPagePrinter(handle);
                }
            }
            finally
            {
                EndDocPrinter(handle);
            }
        }
        finally
        {
            ClosePrinter(handle);
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DocInfo1
    {
        [MarshalAs(UnmanagedType.LPWStr)] public string DocName;
        [MarshalAs(UnmanagedType.LPWStr)] public string? OutputFile;
        [MarshalAs(UnmanagedType.LPWStr)] public string DataType;
    }

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool OpenPrinter(string printerName, out IntPtr handle, IntPtr defaults);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool ClosePrinter(IntPtr handle);

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool StartDocPrinter(IntPtr handle, int level, ref DocInfo1 docInfo);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool EndDocPrinter(IntPtr handle);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool StartPagePrinter(IntPtr handle);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool EndPagePrinter(IntPtr handle);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool WritePrinter(IntPtr handle, IntPtr bytes, int count, out int written);
}
