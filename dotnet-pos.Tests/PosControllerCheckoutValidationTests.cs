using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaApp.Controllers;
using PharmaApp.DataBase;
using PharmaApp.Entity.Models;

namespace dotnet_pos.Tests;

public class PosControllerCheckoutValidationTests
{
    [Fact]
    public async Task Create_UnderpaidInvoice_IsRejected_AndNothingIsSaved()
    {
        await using var db = NewDb();
        SeedCashierAndShift(db);
        var controller = NewController(db);

        var result = await controller.Create(ValidRequest(paymentAmount: 99.99m, lineTotal: 100m));

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Contains("Payments total", badRequest.Value?.ToString());
        Assert.Equal(0, await db.Pos.CountAsync());
        Assert.Equal(0, await db.PosPayments.CountAsync());
        Assert.Equal(0, await db.PosItems.CountAsync());
    }

    [Fact]
    public async Task Create_OverpaidInvoice_IsRejected_AndNothingIsSaved()
    {
        await using var db = NewDb();
        SeedCashierAndShift(db);
        var controller = NewController(db);

        var result = await controller.Create(ValidRequest(paymentAmount: 100.01m, lineTotal: 100m));

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(0, await db.Pos.CountAsync());
    }

    [Fact]
    public async Task Create_SplitPaymentMismatch_IsRejected()
    {
        await using var db = NewDb();
        SeedCashierAndShift(db);
        var controller = NewController(db);

        var request = ValidRequest(paymentAmount: 0m, lineTotal: 100m);
        request.Payments =
        [
            new PosController.CreatePosPaymentRequest { Method = PosPaymentMethod.Cash, Amount = 40m },
            new PosController.CreatePosPaymentRequest { Method = PosPaymentMethod.Card, Amount = 50m },
        ];

        var result = await controller.Create(request);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(0, await db.Pos.CountAsync());
    }

    [Fact]
    public async Task Create_InvalidPaymentMethod_IsRejected()
    {
        await using var db = NewDb();
        SeedCashierAndShift(db);
        var controller = NewController(db);

        var request = ValidRequest(paymentAmount: 100m, lineTotal: 100m);
        request.Payments.Single().Method = (PosPaymentMethod)999;

        var result = await controller.Create(request);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(0, await db.Pos.CountAsync());
    }

    [Fact]
    public async Task Create_ValidEqualSplit_IsSaved()
    {
        await using var db = NewDb();
        SeedCashierAndShift(db);
        var controller = NewController(db);

        var request = ValidRequest(paymentAmount: 0m, lineTotal: 100m);
        request.Payments =
        [
            new PosController.CreatePosPaymentRequest { Method = PosPaymentMethod.Cash, Amount = 30m },
            new PosController.CreatePosPaymentRequest { Method = PosPaymentMethod.Card, Amount = 20m },
            new PosController.CreatePosPaymentRequest { Method = PosPaymentMethod.Insurance, Amount = 20m },
            new PosController.CreatePosPaymentRequest { Method = PosPaymentMethod.Points, Amount = 15m },
            new PosController.CreatePosPaymentRequest { Method = PosPaymentMethod.Other, Amount = 15m },
        ];

        var result = await controller.Create(request);

        Assert.IsType<CreatedAtActionResult>(result);
        var sale = await db.Pos.Include(p => p.Payments).SingleAsync();
        Assert.Equal(100m, sale.TotalAmount);
        Assert.Equal(100m, sale.Payments.Sum(p => p.Amount));
    }

    private static PosController.CreatePosRequest ValidRequest(decimal paymentAmount, decimal lineTotal) => new()
    {
        InvoiceNo = "TEST-000001",
        Items =
        [
            new PosController.CreatePosLineRequest
            {
                Barcode = "1234567890123",
                Name = "Test item",
                Qty = 1m,
                UnitPrice = lineTotal,
                VatRate = 0m,
                LineTotal = lineTotal,
            },
        ],
        Payments = [new PosController.CreatePosPaymentRequest { Method = PosPaymentMethod.Cash, Amount = paymentAmount }],
    };

    private static AppDbContext NewDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        return new AppDbContext(options);
    }

    private static void SeedCashierAndShift(AppDbContext db)
    {
        db.Cashiers.Add(new Cashier { Id = 1, Username = "test", PasswordHash = "x", FullName = "Test Cashier" });
        db.Shifts.Add(new Shift { Id = 1, CashierId = 1, Status = ShiftStatus.Open });
        db.SaveChanges();
    }

    private static PosController NewController(AppDbContext db)
    {
        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, "1")],
                authenticationType: "Test")),
        };

        return new PosController(db)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
        };
    }
}
