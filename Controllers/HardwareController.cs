using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaApp.Hardware;
using PharmaApp.Security;

namespace PharmaApp.Controllers;

// Local hardware surface for the till: payment terminal + cash drawer. Every endpoint requires a
// signed-in cashier; changing the configuration requires an admin. The browser calls this on
// localhost; the drivers themselves never run in the browser.
[Authorize]
public class HardwareController : Controller
{
    private readonly HardwareService _hardware;
    private readonly ILogger<HardwareController> _logger;

    public HardwareController(HardwareService hardware, ILogger<HardwareController> logger)
    {
        _hardware = hardware;
        _logger = logger;
    }

    private string? UserName => User.Identity?.Name;

    private bool IsAdmin => bool.TryParse(User.FindFirst("isAdmin")?.Value, out var admin) && admin;

    // GET /Hardware/Status - what is configured, without exposing anything sensitive.
    [HttpGet]
    public IActionResult Status()
    {
        var settings = _hardware.Settings;
        return Ok(new
        {
            terminal = settings.TerminalConnection,
            drawer = settings.DrawerConnection,
            serverTime = DateTimeOffset.Now,
        });
    }

    // GET /Hardware/Settings
    [HttpGet]
    public IActionResult Settings() => Ok(_hardware.Settings);

    // PUT /Hardware/Settings - permission-gated; the screen saves the same object the browser form holds.
    [HttpPut]
    [RequirePermission("settings.hardware.edit")]
    public IActionResult Settings([FromBody] HardwareSettings settings)
    {
        try
        {
            return Ok(_hardware.SaveSettings(settings, UserName));
        }
        catch (Exception ex)
        {
            return Fail(ex);
        }
    }

    // POST /Hardware/OpenDrawer - a cashier needs this on a cash sale, so any signed-in user may
    // pulse the drawer. Every pulse is audited with the reason and the verified identity.
    [HttpPost]
    public async Task<IActionResult> OpenDrawer([FromBody] DrawerOpenRequest request, CancellationToken ct)
    {
        try
        {
            return Ok(await _hardware.OpenDrawerAsync(request.Reason, UserName, ct));
        }
        catch (Exception ex)
        {
            return Fail(ex);
        }
    }

    // POST /Hardware/TerminalSale - charge one card tender.
    [HttpPost]
    public async Task<IActionResult> TerminalSale([FromBody] TerminalSaleRequest request, CancellationToken ct)
    {
        try
        {
            return Ok(await _hardware.ChargeAsync(request, UserName, ct));
        }
        catch (Exception ex)
        {
            return Fail(ex);
        }
    }

    // POST /Hardware/TerminalCancel - reverse an approved card tender (failed sale, full refund).
    [HttpPost]
    public async Task<IActionResult> TerminalCancel([FromBody] ReferenceRequest request, CancellationToken ct)
    {
        try
        {
            return Ok(await _hardware.CancelAsync(request.Reference, UserName, ct));
        }
        catch (Exception ex)
        {
            return Fail(ex);
        }
    }

    // GET /Hardware/TerminalStatus?reference=...
    [HttpGet]
    public IActionResult TerminalStatus([FromQuery] string reference)
    {
        try
        {
            return Ok(_hardware.Status(reference));
        }
        catch (Exception ex)
        {
            return Fail(ex);
        }
    }

    // POST /Hardware/ShowCustomerDisplay - two short ASCII lines on the customer display.
    [HttpPost]
    public async Task<IActionResult> ShowCustomerDisplay([FromBody] CustomerDisplayRequest request, CancellationToken ct)
    {
        try
        {
            return Ok(await _hardware.ShowCustomerDisplayAsync(request.Line1, request.Line2, ct));
        }
        catch (Exception ex)
        {
            return Fail(ex);
        }
    }

    private IActionResult Fail(Exception ex)
    {
        if (ex is HardwareException hardware)
            return StatusCode(hardware.StatusCode, new { message = hardware.Message });
        _logger.LogError(ex, "Unexpected hardware failure.");
        return StatusCode(500, new { message = "Hardware operation failed." });
    }
}

public sealed class ReferenceRequest
{
    public string Reference { get; set; } = "";
}
