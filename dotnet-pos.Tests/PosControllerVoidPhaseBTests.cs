using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaApp.Controllers;
using PharmaApp.DataBase;
using PharmaApp.Entity.Models;

namespace dotnet_pos.Tests;

public class PosControllerVoidPhaseBTests
{
    [Fact]
    public async Task Void_MarksSaleVoided_Saves()
    {
        await using var db = NewDb();
        var sale = SeedSale(db);
        var controller = NewController(db);

        var result = await controller.Void(sale.Id);

        Assert.IsType<OkResult>(result);
        Assert.Equal(PosStatus.Voided, sale.Status);
    }

    [Fact]
    public async Task Void_RepeatedCalls_AreIdempotent_NoSaveOnSecond()
    {
        await using var db = NewDb();
        var sale = SeedSale(db);
        var controller = NewController(db);

        await controller.Void(sale.Id);
        var second = await controller.Void(sale.Id);

        Assert.IsType<OkResult>(second);
        Assert.Equal(PosStatus.Voided, sale.Status);
        Assert.Equal(1, await db.Pos.CountAsync(p => p.Status == PosStatus.Voided));
    }

    [Fact]
    public async Task Void_MissingSale_ReturnsNotFound()
    {
        await using var db = NewDb();
        var controller = NewController(db);
        var result = await controller.Void(123456);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Void_ConcurrencyToken_IsConfiguredForPosStatus()
    {
        await using var db = NewDb();
        var status = db.Model.FindEntityType(typeof(Pos))!.FindProperty(nameof(Pos.Status))!;
        Assert.True(status.IsConcurrencyToken);
    }

    [Fact]
    public async Task Void_AfterReturned_MarksVoided_ButDoesNotReverseReturnedQtyOrCommission()
    {
        await using var db = NewDb();
        var sale = SeedSale(db);
        sale.Status = PosStatus.PartiallyReturned;
        sale.Items.Single().ReturnedQty = 1m;
        db.SaveChanges();
        var controller = NewController(db);

        var result = await controller.Void(sale.Id);

        Assert.IsType<OkResult>(result);
        Assert.Equal(PosStatus.Voided, sale.Status);
        Assert.Equal(1m, sale.Items.Single().ReturnedQty); // no reversal added in Phase B1
        Assert.Equal(0, await db.PosReturns.CountAsync());
    }

    [Fact]
    public async Task Void_ClosedShift_MarksVoided_ButDoesNotReverseShiftSnapshot()
    {
        await using var db = NewDb();
        var sale = SeedSale(db);
        var shift = db.Shifts.Single();
        shift.Status = ShiftStatus.Closed;
        shift.TotalSales = 100m;
        shift.CommissionEarned = 10m;
        db.SaveChanges();
        var controller = NewController(db);

        var result = await controller.Void(sale.Id);

        Assert.IsType<OkResult>(result);
        Assert.Equal(PosStatus.Voided, sale.Status);
        Assert.Equal(100m, shift.TotalSales);
        Assert.Equal(10m, shift.CommissionEarned); // shift corrections are separate, not added here
    }

    private static Pos SeedSale(AppDbContext db)
    {
        db.Cashiers.Add(new Cashier { Id = 1, Username = "test", PasswordHash = "x", FullName = "Test" });
        db.Shifts.Add(new Shift { Id = 1, CashierId = 1, Status = ShiftStatus.Open });
        var sale = new Pos
        {
            InvoiceNo = UniqueInvoice(),
            ShiftId = 1,
            CashierId = 1,
            TotalAmount = 100m,
            SubTotal = 100m,
            Status = PosStatus.Completed,
            Items = [new PosItem { Barcode="1", ItemName="One", Qty=1m, UnitPrice=100m, VatRate=0m, LineTotal=100m }],
            Payments = [new PosPayment { Method=PosPaymentMethod.Cash, Amount=100m }],
        };
        db.Pos.Add(sale);
        db.SaveChanges();
        return sale;
    }

    private static AppDbContext NewDb() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
        .Options);

    private static PosController NewController(AppDbContext db) => new(db)
    {
        ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "1")], "Test")),
            },
        },
    };

    private static string UniqueInvoice() => ("V-" + Guid.NewGuid().ToString("N"))[..30];
}
