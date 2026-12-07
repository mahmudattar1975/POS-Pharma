using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace PharmaApp.Hardware;

// One pack-level card movement. Amount is the card tender only (never the invoice total when the
// customer pays part cash), Reference is the local idempotency key (invoice no + tender index).
public sealed record TerminalSaleRequest(decimal Amount, string Currency, string Reference, string? CardNetwork);

public sealed record TerminalResult(
    string Reference,
    string Status,
    bool Approved,
    decimal Amount,
    string? AuthCode,
    string? Rrn,
    string? TerminalId,
    string? Message);

public sealed record TerminalStatusResult(
    string Reference,
    string Status,
    bool? Approved,
    decimal? Amount,
    string? AuthCode,
    string? Rrn,
    string? Message);

// Survives for the process lifetime so a retried request with the same reference returns the first
// answer instead of charging twice. A real terminal keeps this in its own journal.
public sealed class MockTerminalState
{
    public ConcurrentDictionary<string, TerminalResult> Transactions { get; } = new();
}

public sealed class PaymentTerminal
{
    private readonly MockTerminalState _mock;
    private readonly ILogger<PaymentTerminal> _logger;

    public PaymentTerminal(MockTerminalState mock, ILogger<PaymentTerminal> logger)
    {
        _mock = mock;
        _logger = logger;
    }

    public async Task<TerminalResult> SaleAsync(HardwareSettings settings, TerminalSaleRequest request, CancellationToken ct)
    {
        if (request.Amount <= 0) throw new HardwareException(400, "The terminal amount must be positive.");
        if (string.IsNullOrWhiteSpace(request.Reference)) throw new HardwareException(400, "A terminal reference is required.");

        switch (settings.TerminalConnection)
        {
            case "mock":
                return await MockSaleAsync(settings, request, ct);
            case "tcp":
            case "serial":
            case "cloud":
                // Deliberate: no invented protocol. The vendor's integration manual/SDK defines the
                // messages, and a guessed frame could charge the wrong amount or hang the till.
                throw new HardwareException(
                    501,
                    $"The {settings.TerminalConnection} terminal driver is not installed. Provide the terminal's integration manual or SDK.");
            default:
                throw new HardwareException(400, "The payment terminal is disabled in Settings > Hardware.");
        }
    }

    public Task<TerminalResult> CancelAsync(HardwareSettings settings, string reference, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(reference)) throw new HardwareException(400, "A terminal reference is required.");
        switch (settings.TerminalConnection)
        {
            case "mock":
                if (!_mock.Transactions.TryGetValue(reference, out var existing))
                    throw new HardwareException(404, "No terminal transaction with that reference.");
                var cancelled = existing with { Status = "cancelled", Approved = false, Message = "Mock terminal cancelled." };
                _mock.Transactions[reference] = cancelled;
                return Task.FromResult(cancelled);
            case "tcp":
            case "serial":
            case "cloud":
                throw new HardwareException(501, $"The {settings.TerminalConnection} terminal driver is not installed.");
            default:
                throw new HardwareException(400, "The payment terminal is disabled in Settings > Hardware.");
        }
    }

    public TerminalStatusResult Status(HardwareSettings settings, string reference)
    {
        if (string.IsNullOrWhiteSpace(reference)) throw new HardwareException(400, "A terminal reference is required.");
        switch (settings.TerminalConnection)
        {
            case "mock":
                return _mock.Transactions.TryGetValue(reference, out var txn)
                    ? new TerminalStatusResult(txn.Reference, txn.Status, txn.Approved, txn.Amount, txn.AuthCode, txn.Rrn, txn.Message)
                    : new TerminalStatusResult(reference, "not_found", null, null, null, null, "No terminal transaction with that reference.");
            case "tcp":
            case "serial":
            case "cloud":
                throw new HardwareException(501, $"The {settings.TerminalConnection} terminal driver is not installed.");
            default:
                throw new HardwareException(400, "The payment terminal is disabled in Settings > Hardware.");
        }
    }

    private async Task<TerminalResult> MockSaleAsync(HardwareSettings settings, TerminalSaleRequest request, CancellationToken ct)
    {
        // First answer wins: a retry after a timeout must never overwrite an approval.
        if (_mock.Transactions.TryGetValue(request.Reference, out var existing)) return existing;

        // Visible delay so the checkout's waiting state is exercised like a real terminal.
        await Task.Delay(300, ct);

        var authCode = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        var rrn = ((long)RandomNumberGenerator.GetInt32(0, 1_000_000) * 1_000_000
                   + RandomNumberGenerator.GetInt32(0, 1_000_000)).ToString("D12");
        var result = new TerminalResult(
            request.Reference,
            "approved",
            true,
            request.Amount,
            authCode,
            rrn,
            string.IsNullOrWhiteSpace(settings.TerminalId) ? "MOCK" : settings.TerminalId,
            "Mock terminal approved.");
        _logger.LogInformation("Mock terminal approved {Reference} for {Amount}.", request.Reference, request.Amount);
        return _mock.Transactions.GetOrAdd(request.Reference, result);
    }
}
