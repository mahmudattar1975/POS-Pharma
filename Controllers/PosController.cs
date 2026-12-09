using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PharmaApp.DataBase;
using PharmaApp.Entity.Models;
using PharmaApp.Validation;

namespace PharmaApp.Controllers;

[Authorize]
public class PosController : Controller
{
    private const string IdempotencyKeyIndexName = "IX_pos_IdempotencyKey";
    private const int IdempotencyKeyMaxLength = 200;

    private readonly AppDbContext _db;

    public PosController(AppDbContext db)
    {
        _db = db;
    }

    private int CurrentCashierId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // Explicit response shapes, never raw EF entities - returning entities directly leaks
    // sensitive fields reachable through navigation properties (e.g. Pos.Cashier.PasswordHash)
    // and, with Pos<->Shift<->Sales now linked both ways, causes a circular-reference JSON
    // serialization crash (Pos.Shift.Sales contains the same Pos again).
    public class PosItemResponse
    {
        public int Id { get; set; }
        public string Barcode { get; set; } = default!;
        public string ItemName { get; set; } = default!;
        public decimal Qty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal VatRate { get; set; }
        public decimal LineTotal { get; set; }
        public decimal ReturnedQty { get; set; }
        public decimal CommissionAmount { get; set; }
    }

    public class PosPaymentResponse
    {
        public PosPaymentMethod Method { get; set; }
        public decimal Amount { get; set; }
    }

    public class PosResponse
    {
        public int Id { get; set; }
        public string InvoiceNo { get; set; } = default!;
        public DateTime SaleDate { get; set; }
        public int CashierId { get; set; }
        public string? CashierName { get; set; }
        public int ShiftId { get; set; }
        public string? CustomerName { get; set; }
        public decimal SubTotal { get; set; }
        public decimal VatAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public PosPaymentMethod PaymentMethod { get; set; }
        public PosStatus Status { get; set; }
        public List<PosItemResponse> Items { get; set; } = new();
        public List<PosPaymentResponse> Payments { get; set; } = new();
        // True when an IdempotencyKey retry returned an already-committed sale instead of inserting.
        public bool Duplicate { get; set; }
    }

    private static PosResponse ToResponse(Pos p, bool duplicate = false) => new()
    {
        Id = p.Id,
        InvoiceNo = p.InvoiceNo,
        SaleDate = p.SaleDate,
        CashierId = p.CashierId,
        CashierName = p.CashierName,
        ShiftId = p.ShiftId,
        CustomerName = p.CustomerName,
        SubTotal = p.SubTotal,
        VatAmount = p.VatAmount,
        TotalAmount = p.TotalAmount,
        PaymentMethod = p.PaymentMethod,
        Status = p.Status,
        Items = p.Items.Select(i => new PosItemResponse
        {
            Id = i.Id,
            Barcode = i.Barcode,
            ItemName = i.ItemName,
            Qty = i.Qty,
            UnitPrice = i.UnitPrice,
            VatRate = i.VatRate,
            LineTotal = i.LineTotal,
            ReturnedQty = i.ReturnedQty,
            CommissionAmount = i.CommissionAmount,
        }).ToList(),
        Payments = p.Payments.Select(pay => new PosPaymentResponse
        {
            Method = pay.Method,
            Amount = pay.Amount,
        }).ToList(),
        Duplicate = duplicate,
    };

    // GET /Pos
    public async Task<IActionResult> Index()
    {
        var sales = await _db.Pos
            .Include(p => p.Items)
            .Include(p => p.Payments)
            .OrderByDescending(p => p.SaleDate)
            .ToListAsync();
        return Ok(sales.Select(p => ToResponse(p)));
    }

    // GET /Pos/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var sale = await _db.Pos
            .Include(p => p.Items)
            .Include(p => p.Payments)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (sale == null) return NotFound();
        return Ok(ToResponse(sale));
    }

    // The React POS screen already runs its own full pricing pipeline (offers, customer-tier
    // discounts, manual line discounts, FEFO batch pricing) before checkout - this endpoint's job
    // is to mirror that already-decided sale for commission/shift/cash-drawer tracking, not to
    // recompute pricing a second time from a separate catalog. So UnitPrice/VatRate/LineTotal here
    // are what the cashier's screen actually charged (post all discounts), trusted as given - the
    // one thing still computed authoritatively server-side is the commission itself (the rate is
    // never client-controlled, looked up from CommissionItem by the line's barcode).
    public class CreatePosLineRequest
    {
        public string Barcode { get; set; } = default!;
        public string Name { get; set; } = default!;
        public decimal Qty { get; set; } = 1;
        public decimal UnitPrice { get; set; } // VAT-exclusive, net of any discount already applied
        public decimal VatRate { get; set; }
        public decimal LineTotal { get; set; } // VAT-inclusive total actually charged for this line
    }

    public class CreatePosPaymentRequest
    {
        public PosPaymentMethod Method { get; set; }
        public decimal Amount { get; set; }
    }

    public class CreatePosRequest
    {
        public string? InvoiceNo { get; set; } // the real invoice number the frontend already generated (SIM-/STD-), kept in sync for reconciliation
        public string? CustomerName { get; set; }
        public List<CreatePosPaymentRequest> Payments { get; set; } = new();
        public List<CreatePosLineRequest> Items { get; set; } = new();
        // Optional caller-generated retry key. When present, repeated identical requests replay
        // the committed sale; reuse with different business payload returns 409 Conflict.
        public string? IdempotencyKey { get; set; }
    }

    // POST /Pos/Create
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePosRequest request)
    {
        if (request.Items == null || request.Items.Count == 0)
            return BadRequest("A POS sale needs at least one item.");
        if (request.Payments == null || request.Payments.Count == 0)
            return BadRequest("A POS sale needs at least one payment.");

        var idempotencyKey = string.IsNullOrWhiteSpace(request.IdempotencyKey)
            ? null
            : request.IdempotencyKey.Trim();
        if (idempotencyKey != null && idempotencyKey.Length > IdempotencyKeyMaxLength)
            return BadRequest($"IdempotencyKey cannot exceed {IdempotencyKeyMaxLength} characters.");

        string? requestHash = null;
        if (idempotencyKey != null)
        {
            requestHash = CheckoutRequestFingerprint.Compute(request);
            var existing = await FindByIdempotencyKeyAsync(idempotencyKey);
            if (existing != null)
                return ResolveIdempotentReplay(existing, requestHash);
        }

        IDbContextTransaction? transaction = _db.Database.IsRelational()
            ? await _db.Database.BeginTransactionAsync()
            : null;
        await using (transaction)
        {
            try
            {
                var cashier = await _db.Cashiers.FindAsync(CurrentCashierId);
                if (cashier == null) return Unauthorized();

                var openShift = await _db.Shifts
                    .FirstOrDefaultAsync(s => s.CashierId == CurrentCashierId && s.Status == ShiftStatus.Open);
                if (openShift == null)
                    return BadRequest("No open shift/drawer for this cashier. Open the drawer before making a sale.");

                var today = DateTime.Today;
                var sale = new Pos
                {
                    InvoiceNo = string.IsNullOrWhiteSpace(request.InvoiceNo) ? "POS-" + DateTime.Now.ToString("yyyyMMddHHmmssfff") : request.InvoiceNo,
                    SaleDate = DateTime.Now,
                    CreatedOn = DateTime.Now,
                    CashierId = cashier.Id,
                    CashierName = cashier.FullName,
                    ShiftId = openShift.Id,
                    CustomerName = request.CustomerName,
                    IdempotencyKey = idempotencyKey,
                    RequestHash = requestHash,
                    // Display-only "representative" method for a split sale, same convention the receipt
                    // itself uses for ZATCA's single-payment-means field - the real breakdown is Payments.
                    PaymentMethod = request.Payments.OrderByDescending(p => p.Amount).First().Method,
                    Status = PosStatus.Completed,
                };

                foreach (var line in request.Items)
                {
                    if (line.Qty <= 0) return BadRequest($"Item '{line.Name}': quantity must be greater than zero.");
                    if (string.IsNullOrWhiteSpace(line.Barcode)) return BadRequest($"Item '{line.Name}' has no barcode to match against the commission list.");

                    // dbo.items (owned by the React app) is the only item master; this backend keeps just
                    // the barcode snapshot on the line and matches CommissionItem by that barcode.
                    var commission = await ComputeCommission(line.Barcode, line.Qty, line.UnitPrice, today);

                    sale.Items.Add(new PosItem
                    {
                        Barcode = line.Barcode,
                        ItemName = line.Name,
                        Qty = line.Qty,
                        UnitPrice = line.UnitPrice,
                        VatRate = line.VatRate,
                        LineTotal = line.LineTotal,
                        CommissionAmount = commission,
                    });
                }

                foreach (var payment in request.Payments)
                {
                    if (payment.Amount <= 0) return BadRequest("Each payment must have an amount greater than zero.");
                    sale.Payments.Add(new PosPayment { Method = payment.Method, Amount = payment.Amount });
                }

                sale.SubTotal = sale.Items.Sum(i => i.Qty * i.UnitPrice);
                sale.VatAmount = sale.Items.Sum(i => i.Qty * i.UnitPrice * i.VatRate);
                sale.TotalAmount = sale.Items.Sum(i => i.LineTotal);

                // Checkout integrity gate (Phase A1): server-side verification that every line amount is
                // non-negative, invoice total == sum(line totals), payments are valid tenders, and
                // sum(payments) == invoice total. Deliberately does NOT require SubTotal + VatAmount ==
                // TotalAmount: per-unit VAT rounding can drift one halala on valid invoices.
                var checkoutError = CheckoutValidator.ValidateCompletedSale(sale);
                if (checkoutError != null)
                    return BadRequest(checkoutError);

                _db.Pos.Add(sale);
                await _db.SaveChangesAsync();

                if (transaction != null)
                    await transaction.CommitAsync();

                return CreatedAtAction(nameof(Details), new { id = sale.Id }, ToResponse(sale));
            }
            catch (DbUpdateException ex) when (idempotencyKey != null && IsUniqueViolation(ex, IdempotencyKeyIndexName))
            {
                // Concurrent retry: another request committed the same key first. Roll this request
                // back, then replay the winner if payload identity matches; otherwise return conflict.
                if (transaction != null)
                    await transaction.RollbackAsync();
                _db.ChangeTracker.Clear();

                var existing = await FindByIdempotencyKeyAsync(idempotencyKey);
                if (existing == null)
                    throw;

                return ResolveIdempotentReplay(existing, requestHash!);
            }
        }
    }

    private async Task<Pos?> FindByIdempotencyKeyAsync(string key)
    {
        return await _db.Pos
            .Include(p => p.Items)
            .Include(p => p.Payments)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdempotencyKey == key);
    }

    private IActionResult ResolveIdempotentReplay(Pos existing, string requestHash)
    {
        return string.Equals(existing.RequestHash, requestHash, StringComparison.Ordinal)
            ? Ok(ToResponse(existing, duplicate: true))
            : Conflict("This IdempotencyKey was already used with a different checkout payload.");
    }

    private static bool IsUniqueViolation(Exception exception, string objectName)
    {
        for (Exception? current = exception; current != null; current = current.InnerException)
        {
            if (current.Message.Contains(objectName, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return exception.ToString().Contains(objectName, StringComparison.OrdinalIgnoreCase);
    }

    // POST /Pos/Void/5
    [HttpPost]
    public async Task<IActionResult> Void(int id)
    {
        IDbContextTransaction? transaction = _db.Database.IsRelational()
            ? await _db.Database.BeginTransactionAsync()
            : null;
        await using (transaction)
        {
            try
            {
                var sale = await _db.Pos.FindAsync(id);
                if (sale == null) return NotFound();

                // Idempotent repeated void: the requested end state is already committed.
                if (sale.Status == PosStatus.Voided)
                    return Ok();

                sale.Status = PosStatus.Voided;
                await _db.SaveChangesAsync();
                if (transaction != null)
                    await transaction.CommitAsync();
                return Ok();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (transaction != null)
                    await transaction.RollbackAsync();
                _db.ChangeTracker.Clear();

                // A concurrent void may have won. If another return/change won instead, do not
                // hide it as success; caller must reload + review.
                var current = await _db.Pos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
                if (current?.Status == PosStatus.Voided)
                    return Ok();

                return Conflict("This sale changed concurrently. Reload it before voiding.");
            }
        }
    }

    // Shared commission lookup. The amount is computed once here and stored on the PosItem as a
    // snapshot - a later edit to CommissionItem's rate must never retroactively change what a
    // past month's commission report shows.
    private async Task<decimal> ComputeCommission(string barcode, decimal qty, decimal unitPrice, DateTime onDate)
    {
        var rate = await _db.CommissionItems
            .Where(c => c.Barcode == barcode && c.IsActive && c.ActiveFrom <= onDate && onDate <= c.ActiveTo)
            .FirstOrDefaultAsync();

        if (rate == null) return 0;

        return rate.CommissionType == CommissionType.Flat
            ? rate.CommissionValue * qty
            : rate.CommissionValue * qty * unitPrice;
    }
}
