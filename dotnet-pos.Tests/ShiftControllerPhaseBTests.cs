using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaApp.Controllers;
using PharmaApp.DataBase;
using PharmaApp.Entity.Models;

namespace dotnet_pos.Tests;

public class ShiftControllerPhaseBTests
{
    [Fact]
    public async Task Close_CashSalesSplitCard_OpeningFloat_CashVariance_UsesCashLegsOnly()
    {
        await using var db = NewDb();
        SeedShiftAndSale(db, PosPaymentMethod.Cash, PosPaymentMethod.Card);
        var controller = NewController(db);

        var result = await controller.Close(new ShiftController.CloseShiftRequest { ClosingAmount = 110m });

        var ok = Assert.IsType<OkObjectResult>(result);
        var json = System.Text.Json.JsonSerializer.Serialize(ok.Value);
        Assert.Contains("\"ExpectedCash\":110", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"CashVariance\":0", json, StringComparison.OrdinalIgnoreCase);
        var shift = await db.Shifts.SingleAsync();
        Assert.Equal(ShiftStatus.Closed, shift.Status);
        Assert.Equal(100m, shift.TotalSales);
        Assert.Equal(0m, shift.TotalReturns);
    }

    [Fact]
    public async Task Close_OriginalShiftCommissionClawback_FromReturns_IsIncludedOnce()
    {
        await using var db = NewDb();
        var shift = SeedShiftAndSale(db, PosPaymentMethod.Cash);
        shift.Status = ShiftStatus.Open;
        shift.CommissionEarned = null;
        var sale = db.Pos.Single();
        var returnShift = new Shift { Id = 2, CashierId = shift.CashierId, Status = ShiftStatus.Open };
        db.Shifts.Add(returnShift);
        db.SaveChanges();

        var item = sale.Items.Single();
        item.CommissionAmount = 10m;
        db.SaveChanges();

        // Put a return against this shift's original sale in another shift/processing drawer.
        // `PosReturnController.Create` would create it; seed the same rows here to isolate Close.
        var posReturn = new PosReturn
        {
            OriginalPosId = sale.Id,
            CashierId = shift.CashierId,
            ShiftId = returnShift.Id,
            ReturnDate = DateTime.Now,
            TotalRefund = 50m,
            Items = [new PosReturnItem { PosItemId = item.Id, Qty = 1m, RefundAmount = 50m, CommissionClawback = -5m }],
        };
        db.PosReturns.Add(posReturn);
        db.SaveChanges();

        var result = await controller(db).Close(new ShiftController.CloseShiftRequest { ClosingAmount = 50m });

        Assert.IsType<OkObjectResult>(result);
        var closed = db.Shifts.Single(s => s.Id == shift.Id);
        Assert.Equal(5m, closed.CommissionEarned); // +10 original commission -5 clawback
    }

    [Fact]
    public async Task Close_ConcurrencyTokens_AreConfiguredForShiftStatusAndCommission()
    {
        await using var db = NewDb();
        var status = db.Model.FindEntityType(typeof(Shift))!.FindProperty(nameof(Shift.Status))!;
        var commission = db.Model.FindEntityType(typeof(Shift))!.FindProperty(nameof(Shift.CommissionEarned))!;
        Assert.True(status.IsConcurrencyToken);
        Assert.True(commission.IsConcurrencyToken);
    }

    private static ShiftController controller(AppDbContext db) => NewController(db);

    private static ShiftController NewController(AppDbContext db) => new(db)
    {
        ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "1")], "Test")),
            },
        },
    };

    private static Shift SeedShiftAndSale(AppDbContext db, PosPaymentMethod first, PosPaymentMethod? second = null)
    {
        db.Cashiers.Add(new Cashier { Id = 1, Username = "test", PasswordHash = "x", FullName = "Test" });
        var shift = new Shift { Id = 1, CashierId = 1, Status = ShiftStatus.Open, OpeningFloat = 50m };
        db.Shifts.Add(shift);
        var sale = new Pos
        {
            InvoiceNo = UniqueInvoice(),
            ShiftId = shift.Id,
            CashierId = shift.CashierId,
            SaleDate = DateTime.Now,
            CreatedOn = DateTime.Now,
            TotalAmount = 100m,
            SubTotal = 100m,
            Status = PosStatus.Completed,
            Items = [new PosItem { Barcode="1", ItemName="One", Qty=1m, UnitPrice=100m, VatRate=0m, LineTotal=100m }],
            Payments = [new PosPayment { Method=first, Amount=60m }],
        };
        if (second.HasValue)
        {
            sale.Payments.Add(new PosPayment { Method = second.Value, Amount = 40m });
        }
        else
        {
            sale.Payments.Single().Amount = 100m;
        }
        db.Pos.Add(sale);
        db.SaveChanges();
        return shift;
    }

    private static AppDbContext NewDb() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
        .Options);

    private static string UniqueInvoice() => ("S-" + Guid.NewGuid().ToString("N"))[..30];
}
