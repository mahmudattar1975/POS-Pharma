using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace PharmaApp.Hardware;

// Mirrors the browser's Settings > Hardware form (src/types/hardware.ts). The same field names are
// used on purpose: the screen PUTs its form object straight to this service.
public sealed class HardwareSettings
{
    public string TerminalConnection { get; set; } = "disabled";
    public string TerminalAddress { get; set; } = "127.0.0.1";
    public int TerminalPort { get; set; }
    public string TerminalId { get; set; } = "";
    public int TerminalTimeoutMs { get; set; } = 30_000;
    public string SplitTenderMode { get; set; } = "per-tender";
    public string OfflineCardPolicy { get; set; } = "block";

    public string DrawerConnection { get; set; } = "disabled";
    public string DrawerPrinter { get; set; } = "";
    public string DrawerPort { get; set; } = "COM1";
    public int DrawerPin { get; set; }

    // Kept here too so the Settings screen can round-trip its whole form through this service.
    // The browser decides WHEN to ask for a pulse; the service only performs it.
    public bool OpenDrawerOnCashSale { get; set; } = true;
    public bool OpenDrawerOnCashRefund { get; set; } = true;
    public bool OpenDrawerOnShiftOpen { get; set; } = true;

    public string CustomerDisplayConnection { get; set; } = "disabled";
    public string CustomerDisplayAddress { get; set; } = "127.0.0.1";
    public int CustomerDisplayPort { get; set; }
    // USB-serial displays (e.g. BIXOLON BCD series on a virtual COM port) use this instead
    // of the TCP address/port pair; baud/parity are the BCD factory defaults in the driver.
    public string CustomerDisplayPortName { get; set; } = "";
    public int CustomerDisplayColumns { get; set; } = 20;
}

// One JSON file next to the service (hardware-settings.json). A single writer (this app) and a
// lock around every read/write keep a settings save from racing a checkout that is opening the
// drawer. A corrupt/missing file falls back to defaults instead of taking the till down.
public sealed class HardwareSettingsStore
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    private readonly ILogger<HardwareSettingsStore> _logger;
    private readonly string _path;
    private readonly object _gate = new();
    private HardwareSettings _current;

    public HardwareSettingsStore(IWebHostEnvironment env, ILogger<HardwareSettingsStore> logger)
    {
        _logger = logger;
        _path = Path.Combine(env.ContentRootPath, "hardware-settings.json");
        _current = Load();
    }

    public string FilePath => _path;

    public HardwareSettings Current
    {
        get { lock (_gate) return Clone(_current); }
    }

    public HardwareSettings Save(HardwareSettings settings)
    {
        lock (_gate)
        {
            _current = Clone(settings);
            File.WriteAllText(_path, JsonSerializer.Serialize(_current, Json));
            return Clone(_current);
        }
    }

    private HardwareSettings Load()
    {
        if (!File.Exists(_path)) return new HardwareSettings();
        try
        {
            return JsonSerializer.Deserialize<HardwareSettings>(File.ReadAllText(_path), Json) ?? new HardwareSettings();
        }
        catch (Exception ex)
        {
            // Keep selling: the defaults mean no hardware, never a broken checkout.
            _logger.LogWarning(ex, "Could not read {Path}; hardware falls back to defaults.", _path);
            return new HardwareSettings();
        }
    }

    // The settings object is mutable, so callers never get the instance the store holds.
    private static HardwareSettings Clone(HardwareSettings s) =>
        JsonSerializer.Deserialize<HardwareSettings>(JsonSerializer.Serialize(s, Json), Json)!;
}
