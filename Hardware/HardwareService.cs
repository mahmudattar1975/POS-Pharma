namespace PharmaApp.Hardware;

public sealed record DrawerOpenRequest(string? Reason);

// One entry point for the controller: reads the shared settings, dispatches to the drawer or the
// terminal, and writes the local audit trail. No secrets, card numbers or patient data are logged.
public sealed class HardwareService
{
    private static readonly string[] TerminalConnections = { "disabled", "mock", "tcp", "serial", "cloud" };
    private static readonly string[] DrawerConnections = { "disabled", "mock", "printer", "relay" };
    private static readonly string[] CustomerDisplayConnections = { "disabled", "mock", "tcp", "serial" };

    private readonly HardwareSettingsStore _settings;
    private readonly CashDrawer _drawer;
    private readonly PaymentTerminal _terminal;
    private readonly CustomerDisplay _display;
    private readonly HardwareEventLog _events;

    public HardwareService(
        HardwareSettingsStore settings,
        CashDrawer drawer,
        PaymentTerminal terminal,
        CustomerDisplay display,
        HardwareEventLog events)
    {
        _settings = settings;
        _drawer = drawer;
        _terminal = terminal;
        _display = display;
        _events = events;
    }

    public HardwareSettings Settings => _settings.Current;

    public HardwareSettings SaveSettings(HardwareSettings settings, string? user)
    {
        Validate(settings);
        var saved = _settings.Save(settings);
        _events.Append(new
        {
            at = DateTimeOffset.Now,
            kind = "settings_saved",
            user,
            terminal = saved.TerminalConnection,
            drawer = saved.DrawerConnection,
        });
        return saved;
    }

    public async Task<DrawerResult> OpenDrawerAsync(string? reason, string? user, CancellationToken ct)
    {
        var settings = Settings;
        try
        {
            var result = await _drawer.OpenAsync(settings, ct);
            _events.Append(new
            {
                at = DateTimeOffset.Now,
                kind = "drawer_open",
                user,
                reason,
                result.Connection,
                status = result.Opened ? "opened" : "failed",
                result.Message,
            });
            return result;
        }
        catch (Exception ex)
        {
            _events.Append(new
            {
                at = DateTimeOffset.Now,
                kind = "drawer_open",
                user,
                reason,
                status = "failed",
                message = ex.Message,
            });
            throw;
        }
    }

    public async Task<TerminalResult> ChargeAsync(TerminalSaleRequest request, string? user, CancellationToken ct)
    {
        try
        {
            var result = await _terminal.SaleAsync(Settings, request, ct);
            _events.Append(new
            {
                at = DateTimeOffset.Now,
                kind = "terminal_sale",
                user,
                request.Reference,
                request.Amount,
                request.CardNetwork,
                result.Status,
                result.AuthCode,
                result.Rrn,
            });
            return result;
        }
        catch (Exception ex)
        {
            _events.Append(new
            {
                at = DateTimeOffset.Now,
                kind = "terminal_sale",
                user,
                request.Reference,
                request.Amount,
                status = "failed",
                message = ex.Message,
            });
            throw;
        }
    }

    public async Task<TerminalResult> CancelAsync(string reference, string? user, CancellationToken ct)
    {
        var result = await _terminal.CancelAsync(Settings, reference, ct);
        _events.Append(new
        {
            at = DateTimeOffset.Now,
            kind = "terminal_cancel",
            user,
            reference,
            result.Status,
        });
        return result;
    }

    public TerminalStatusResult Status(string reference) => _terminal.Status(Settings, reference);

    // Cosmetic output, not an audited movement: the display changes on every total. Failures are
    // logged by the controller and never block the sale.
    public Task<CustomerDisplayResult> ShowCustomerDisplayAsync(string? line1, string? line2, CancellationToken ct) =>
        _display.ShowAsync(Settings, line1, line2, ct);

    // COM1..COM999, the only shape SerialPort accepts for a hardware port name.
    private static bool IsComPortName(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        var name = value.Trim();
        if (!name.StartsWith("COM", StringComparison.OrdinalIgnoreCase)) return false;
        var digits = name[3..];
        return digits.Length is >= 1 and <= 3 && int.TryParse(digits, out var n) && n >= 1;
    }

    // Same rules as the browser form (src/utils/hardware.ts): reject an impossible configuration
    // here too, because this endpoint can be called without the screen.
    private static void Validate(HardwareSettings s)
    {
        if (!TerminalConnections.Contains(s.TerminalConnection))
            throw new HardwareException(400, "Unknown terminal connection.");
        if (!DrawerConnections.Contains(s.DrawerConnection))
            throw new HardwareException(400, "Unknown drawer connection.");

        if (s.TerminalConnection != "disabled")
        {
            if (string.IsNullOrWhiteSpace(s.TerminalAddress))
                throw new HardwareException(400, "The terminal address is required.");
            if (s.TerminalConnection == "tcp" && s.TerminalPort is < 1 or > 65535)
                throw new HardwareException(400, "The terminal port must be 1-65535.");
            if (s.TerminalTimeoutMs is < 1000 or > 120000)
                throw new HardwareException(400, "The terminal timeout must be 1000-120000 ms.");
            if (s.TerminalConnection == "cloud" && string.IsNullOrWhiteSpace(s.TerminalId))
                throw new HardwareException(400, "Cloud terminals need the terminal ID.");
        }

        if (s.DrawerConnection == "printer" && string.IsNullOrWhiteSpace(s.DrawerPrinter))
            throw new HardwareException(400, "The receipt printer name is required.");
        if (s.DrawerConnection == "relay" && string.IsNullOrWhiteSpace(s.DrawerPort))
            throw new HardwareException(400, "The relay port is required.");
        if (s.DrawerPin is not (0 or 1))
            throw new HardwareException(400, "The drawer kick pin must be 0 or 1.");

        if (!CustomerDisplayConnections.Contains(s.CustomerDisplayConnection))
            throw new HardwareException(400, "Unknown customer display connection.");
        if (s.CustomerDisplayConnection != "disabled")
        {
            if (s.CustomerDisplayColumns is < 16 or > 40)
                throw new HardwareException(400, "The customer display must have 16-40 columns.");
            if (s.CustomerDisplayConnection == "tcp")
            {
                if (string.IsNullOrWhiteSpace(s.CustomerDisplayAddress))
                    throw new HardwareException(400, "The customer display address is required.");
                if (s.CustomerDisplayPort is < 1 or > 65535)
                    throw new HardwareException(400, "The customer display port must be 1-65535.");
            }
            if (s.CustomerDisplayConnection == "serial" && !IsComPortName(s.CustomerDisplayPortName))
                throw new HardwareException(400, "The customer display serial port must look like COM4.");
        }
    }
}
