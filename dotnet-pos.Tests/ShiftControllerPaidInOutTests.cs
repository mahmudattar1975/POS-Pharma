using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaApp.Controllers;
using PharmaApp.DataBase;
using PharmaApp.Entity.Models;

namespace dotnet_pos.Tests;

public class ShiftControllerPaidInOutTests
{
    [Fact]
    public async Task PaidIn_PaidOut_AffectExpectedCash_CloseSummary()
    {
        await using var db = NewDb();
        var shift = SeedShift(db, openingFloat: 100m);
        var cashierId = shift.CashierId;
        SeedCashSale(db, shift, 60m);
        var controller = NewController(db, cashierId);

        var paidIn = await controller.PaidIn(new ShiftController.ShiftCashMovementRequest { Amount = 50m });
        var paidOut = await controller.PaidOut(new ShiftController.ShiftCashMovementRequest { Amount = 20m });
        var close = await controller.Close(new ShiftController.CloseShiftRequest { ClosingAmount = 190m });

        Assert.IsType<OkObjectResult>(paidIn);
        Assert.IsType<OkObjectResult>(paidOut);
        var closedShiftResponse = PaidInOutFromClose(close);
        Assert.Equal(50m, closedShiftResponse.paidIn);
        Assert.Equal(20m, closedShiftResponse.paidOut);

        var json = System.Text.Json.JsonSerializer.Serialize(((OkObjectResult)close).Value);
        Assert.Contains("\"ExpectedCash\":190", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"CashVariance\":0", json, StringComparison.OrdinalIgnoreCase);
        var persisted = await db.Shifts.SingleAsync(s => s.Id == shift.Id);
        Assert.Equal(50m, persisted.PaidIn);
        Assert.Equal(20m, persisted.PaidOut);
    }

    [Fact]
    public async Task Returns_ReduceExpectedCash_AndCashReturned()
    {
        await using var db = NewDb();
        var shift = SeedShift(db, openingFloat: 100m);
        var controller = NewController(db, shift.CashierId);
        SeedCashSale(db, shift, 60m);

        // Seed one return processed in this shift. PosReturnController would create it; isolate Close.
        var sale = db.Pos.Single();
        db.PosReturns.Add(new PosReturn
        {
            OriginalPosId = sale.Id,
            CashierId = shift.CashierId,
            ShiftId = shift.Id,
            ReturnDate = DateTime.Now,
            TotalRefund = 15m,
            Items = [],
        });
        await db.SaveChangesAsync();

        await controller.PaidIn(new ShiftController.ShiftCashMovementRequest { Amount = 50m });
        await controller.PaidOut(new ShiftController.ShiftCashMovementRequest { Amount = 20m });
        var close = await controller.Close(new ShiftController.CloseShiftRequest { ClosingAmount = 175m });

        var ok = Assert.IsType<OkObjectResult>(close);
        var json = System.Text.Json.JsonSerializer.Serialize(ok.Value);
        // Opening 100 + PaidIn 50 + CashSales 60 - CashReturned 15 - PaidOut 20 = 175
        Assert.Contains("\"ExpectedCash\":175", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"CashVariance\":0", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"CashReturned\":15", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"TotalReturns\":15", json, StringComparison.OrdinalIgnoreCase);
        var persisted = await db.Shifts.SingleAsync(s => s.Id == shift.Id);
        Assert.Equal(15m, persisted.TotalReturns);
    }

    [Fact]
    public async Task Close_Returns_PerMethodReconciliation_Totals()
    {
        await using var db = NewDb();
        var shift = SeedShift(db, openingFloat: 100m);
        var controller = NewController(db, shift.CashierId);
        SeedCashSale(db, shift, 60m);
        var sale = db.Pos.Single();

        void AddReturn(PosReturnRefundMethod method, decimal amount) =>
            db.PosReturns.Add(new PosReturn
            {
                OriginalPosId = sale.Id,
                CashierId = shift.CashierId,
                ShiftId = shift.Id,
                ReturnDate = DateTime.Now,
                TotalRefund = amount,
                RefundMethod = method,
                PaidFromDrawer = method == PosReturnRefundMethod.Cash,
            });

        AddReturn(PosReturnRefundMethod.Cash, 1m);
        AddReturn(PosReturnRefundMethod.Card, 2m);
        AddReturn(PosReturnRefundMethod.Insurance, 3m);
        AddReturn(PosReturnRefundMethod.Points, 4m);
        AddReturn(PosReturnRefundMethod.Wasfaty, 5m);
        AddReturn(PosReturnRefundMethod.StoreCredit, 6m);
        AddReturn(PosReturnRefundMethod.OriginalTender, 7m);
        AddReturn(PosReturnRefundMethod.Other, 8m);
        AddReturn(PosReturnRefundMethod.Unknown, 99m); // legacy readable row; not a valid new API method
        await db.SaveChangesAsync();

        var close = await controller.Close(new ShiftController.CloseShiftRequest { ClosingAmount = 159m });
        var ok = Assert.IsType<OkObjectResult>(close);
        var json = System.Text.Json.JsonSerializer.Serialize(ok.Value);

        Assert.Contains("\"TotalReturns\":135", json, StringComparison.OrdinalIgnoreCase); // +99 unknown
        Assert.Contains("\"CashReturned\":1", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"CardReturned\":2", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"InsuranceReturned\":3", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"PointsReturned\":4", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"WasfatyReturned\":5", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"StoreCreditReturned\":6", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"OriginalTenderReturned\":7", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"OtherReturned\":8", json, StringComparison.OrdinalIgnoreCase);
        // OpeningFloat 100 + CashSales 60 - CashReturned 1 = 159; no other returned method reduces cash.
        Assert.Contains("\"ExpectedCash\":159", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"CashVariance\":0", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task OnlyDrawerReturns_ReduceExpectedCash_RegardlessOfRefundMethod()
    {
        await using var db = NewDb();
        var shift = SeedShift(db, openingFloat: 100m);
        var controller = NewController(db, shift.CashierId);
        SeedCashSale(db, shift, 60m);
        var sale = db.Pos.Single();

        // PaidFromDrawer, not RefundMethod.Cash, controls which returns affect drawer reconciliation.
        db.PosReturns.AddRange(
            new PosReturn { OriginalPosId = sale.Id, CashierId = shift.CashierId, ShiftId = shift.Id, ReturnDate = DateTime.Now, TotalRefund = 15m, RefundMethod = PosReturnRefundMethod.Card, PaidFromDrawer = true },
            new PosReturn { OriginalPosId = sale.Id, CashierId = shift.CashierId, ShiftId = shift.Id, ReturnDate = DateTime.Now, TotalRefund = 30m, RefundMethod = PosReturnRefundMethod.Cash, PaidFromDrawer = false });
        await db.SaveChangesAsync();

        var close = await controller.Close(new ShiftController.CloseShiftRequest { ClosingAmount = 145m });
        var ok = Assert.IsType<OkObjectResult>(close);
        var json = System.Text.Json.JsonSerializer.Serialize(ok.Value);

        var persistedDrawerReturn = db.PosReturns.Single(r => r.PaidFromDrawer);
        Assert.Equal(PosReturnRefundMethod.Card, persistedDrawerReturn.RefundMethod);
        Assert.Contains("\"DrawerReturned\":15", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"CashReturned\":30", json, StringComparison.OrdinalIgnoreCase); // separate per-method output, doesn't reduce drawer
        Assert.Contains("\"TotalReturns\":45", json, StringComparison.OrdinalIgnoreCase);
        // OpeningFloat 100 + CashSales 60 - DrawerReturned 15 = 145; CashReturned-not-from-drawer does not reduce.
        Assert.Contains("\"ExpectedCash\":145", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"CashVariance\":0", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task PaidIn_PaidOut_DoNotAffectNonCashSales()
    {
        await using var db = NewDb();
        var shift = SeedShift(db, openingFloat: 100m);
        var controller = NewController(db, shift.CashierId);
        SeedCashSale(db, shift, 60m, PosPaymentMethod.Card);

        await controller.PaidIn(new ShiftController.ShiftCashMovementRequest { Amount = 50m });
        var close = await controller.Close(new ShiftController.CloseShiftRequest { ClosingAmount = 150m });

        var json = System.Text.Json.JsonSerializer.Serialize(((OkObjectResult)close).Value);
        Assert.Contains("\"ExpectedCash\":150", json, StringComparison.OrdinalIgnoreCase); // +PaidIn; no cash from card sale
        Assert.Contains("\"CashVariance\":0", json, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public async Task PaidIn_RejectsNonPositiveAmount(double amount)
    {
        await using var db = NewDb();
        var shift = SeedShift(db);
        var controller = NewController(db, shift.CashierId);

        var result = await controller.PaidIn(new ShiftController.ShiftCashMovementRequest { Amount = (decimal)amount });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(0m, shift.PaidIn);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public async Task PaidOut_RejectsNonPositiveAmount(double amount)
    {
        await using var db = NewDb();
        var shift = SeedShift(db);
        var controller = NewController(db, shift.CashierId);

        var result = await controller.PaidOut(new ShiftController.ShiftCashMovementRequest { Amount = (decimal)amount });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(0m, shift.PaidOut);
    }

    [Fact]
    public async Task PaidIn_PaidOut_RequireOwnOpenShift()
    {
        await using var db = NewDb();
        var shift = SeedShift(db);
        var controller = NewController(db, shift.CashierId);

        shift.Status = ShiftStatus.Closed;
        await db.SaveChangesAsync();

        var paidInClosed = await controller.PaidIn(new ShiftController.ShiftCashMovementRequest { Amount = 1m });
        var paidOutClosed = await controller.PaidOut(new ShiftController.ShiftCashMovementRequest { Amount = 1m });
        Assert.IsType<BadRequestObjectResult>(paidInClosed);
        Assert.IsType<BadRequestObjectResult>(paidOutClosed);

        shift.Status = ShiftStatus.Open;
        await db.SaveChangesAsync();
        var otherController = NewController(db, shift.CashierId + 999);
        var wrongCashier = await otherController.PaidIn(new ShiftController.ShiftCashMovementRequest { Amount = 1m });
        Assert.IsType<BadRequestObjectResult>(wrongCashier);
    }

    [Fact]
    public async Task PaidIn_PaidOut_AreSeparateAndAccumulate()
    {
        await using var db = NewDb();
        var shift = SeedShift(db);
        var controller = NewController(db, shift.CashierId);

        await controller.PaidIn(new ShiftController.ShiftCashMovementRequest { Amount = 10m });
        await controller.PaidIn(new ShiftController.ShiftCashMovementRequest { Amount = 15.50m });
        await controller.PaidOut(new ShiftController.ShiftCashMovementRequest { Amount = 3.25m });

        var current = (OkObjectResult)await controller.Current(); // Current returns open shift
        var json = System.Text.Json.JsonSerializer.Serialize(current.Value);
        Assert.Contains("\"PaidIn\":25.50", json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"PaidOut\":3.25", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ConcurrencyTokens_AreConfiguredForPaidInAndPaidOut()
    {
        await using var db = NewDb();
        var shiftType = db.Model.FindEntityType(typeof(Shift))!;
        Assert.True(shiftType.FindProperty(nameof(Shift.PaidIn))!.IsConcurrencyToken);
        Assert.True(shiftType.FindProperty(nameof(Shift.PaidOut))!.IsConcurrencyToken);
    }

    private static (decimal paidIn, decimal paidOut) PaidInOutFromClose(IActionResult result)
    {
        var ok = Assert.IsType<OkObjectResult>(result);
        var json = System.Text.Json.JsonSerializer.Serialize(ok.Value);
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        var root = doc.RootElement;
        var paidIn = root.EnumerateObject().Single(p => string.Equals(p.Name, "PaidIn", StringComparison.OrdinalIgnoreCase)).Value.GetDecimal();
        var paidOut = root.EnumerateObject().Single(p => string.Equals(p.Name, "PaidOut", StringComparison.OrdinalIgnoreCase)).Value.GetDecimal();
        return (paidIn, paidOut);
    }

    private static Shift SeedShift(AppDbContext db, decimal openingFloat = 100m)
    {
        db.Cashiers.Add(new Cashier { Id = 1, Username = Unique(), PasswordHash = "x", FullName = "Test" });
        db.SaveChanges();
        var shift = new Shift { CashierId = 1, Status = ShiftStatus.Open, OpeningFloat = openingFloat, OpenedAt = DateTime.Now };
        db.Shifts.Add(shift);
        db.SaveChanges();
        return shift;
    }

    private static void SeedCashSale(AppDbContext db, Shift shift, decimal amount, PosPaymentMethod method = PosPaymentMethod.Cash)
    {
        var sale = new Pos
        {
            InvoiceNo = Unique()[..30],
            CashierId = shift.CashierId,
            ShiftId = shift.Id,
            SaleDate = DateTime.Now,
            CreatedOn = DateTime.Now,
            TotalAmount = amount,
            SubTotal = amount,
            Status = PosStatus.Completed,
            Payments = [new PosPayment { Method = method, Amount = amount }],
        };
        db.Pos.Add(sale);
        db.SaveChanges();
    }

    private static AppDbContext NewDb() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
        .Options);

    private static ShiftController NewController(AppDbContext db, int cashierId) => new(db)
    {
        ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, cashierId.ToString())], "Test")),
            },
        },
    };

    private static string Unique() => Guid.NewGuid().ToString("N");
}
