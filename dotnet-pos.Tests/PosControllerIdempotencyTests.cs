using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaApp.Controllers;
using PharmaApp.DataBase;
using PharmaApp.Entity.Models;

namespace dotnet_pos.Tests;

public class PosControllerIdempotencyTests
{
    [Fact]
    public async Task Create_SameIdempotencyKey_AndSamePayload_ReturnsOriginal_AndSavesOnlyOnce()
    {
        await using var db = NewDb();
        SeedCashierAndShift(db);
        var controller = NewController(db);

        var request = ValidRequest();
        request.IdempotencyKey = "checkout-attempt-1";

        var first = await controller.Create(request);
        var second = await controller.Create(request); // retry / double-submit / replay

        var created = Assert.IsType<CreatedAtActionResult>(first);
        var replay = Assert.IsType<OkObjectResult>(second);
        Assert.Equal(1, await db.Pos.CountAsync());
        Assert.Equal(1, await db.PosPayments.CountAsync());
        Assert.Equal(1, await db.PosItems.CountAsync());

        var createdBody = Assert.IsType<PosController.PosResponse>(created.Value);
        var replayBody = Assert.IsType<PosController.PosResponse>(replay.Value);
        Assert.Equal(createdBody.Id, replayBody.Id);
        Assert.Equal(createdBody.InvoiceNo, replayBody.InvoiceNo);
        Assert.True(replayBody.Duplicate);
        Assert.False(createdBody.Duplicate);
    }

    [Fact]
    public async Task Create_SameIdempotencyKey_DifferentPayload_ReturnsConflict_AndDoesNotSaveSecondSale()
    {
        await using var db = NewDb();
        SeedCashierAndShift(db);
        var controller = NewController(db);

        var first = ValidRequest();
        first.IdempotencyKey = "checkout-attempt-2";
        var retry = ValidRequest();
        retry.IdempotencyKey = "checkout-attempt-2";
        retry.CustomerName = "A different customer";

        Assert.IsType<CreatedAtActionResult>(await controller.Create(first));
        var result = await controller.Create(retry);

        Assert.IsType<ConflictObjectResult>(result);
        Assert.Equal(1, await db.Pos.CountAsync());
    }

    [Fact]
    public async Task Create_SameIdempotencyKey_DifferentInvoice_ReturnsConflict()
    {
        await using var db = NewDb();
        SeedCashierAndShift(db);
        var controller = NewController(db);

        var first = ValidRequest();
        first.IdempotencyKey = "checkout-attempt-3";
        var retry = ValidRequest();
        retry.IdempotencyKey = "checkout-attempt-3";
        retry.InvoiceNo = "DIFFERENT-000001";

        await controller.Create(first);
        var result = await controller.Create(retry);

        Assert.IsType<ConflictObjectResult>(result);
        Assert.Equal(1, await db.Pos.CountAsync());
    }

    [Fact]
    public async Task Create_NoIdempotencyKey_KeepsBackwardCompatibleMultipleSales()
    {
        await using var db = NewDb();
        SeedCashierAndShift(db);
        var controller = NewController(db);

        await controller.Create(ValidRequest());
        await controller.Create(ValidRequest());

        Assert.Equal(2, await db.Pos.CountAsync());
    }

    [Fact]
    public async Task Create_BlankIdempotencyKey_IsTreatedAsAbsent()
    {
        await using var db = NewDb();
        SeedCashierAndShift(db);
        var controller = NewController(db);

        var first = ValidRequest();
        first.IdempotencyKey = "   ";
        var second = ValidRequest();
        second.IdempotencyKey = "";

        await controller.Create(first);
        await controller.Create(second);

        Assert.Equal(2, await db.Pos.CountAsync());
    }

    [Fact]
    public async Task Create_TooLongIdempotencyKey_IsRejected()
    {
        await using var db = NewDb();
        SeedCashierAndShift(db);
        var controller = NewController(db);

        var request = ValidRequest();
        request.IdempotencyKey = new string('x', 201);

        var result = await controller.Create(request);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(0, await db.Pos.CountAsync());
    }

    [Fact]
    public async Task Create_RejectedRequestWithIdempotencyKey_CanBeRetriedWithCorrectedPayload()
    {
        await using var db = NewDb();
        SeedCashierAndShift(db);
        var controller = NewController(db);

        var rejected = ValidRequest();
        rejected.IdempotencyKey = "checkout-attempt-4";
        rejected.Payments.Single().Amount = 1m;

        var bad = await controller.Create(rejected);
        Assert.IsType<BadRequestObjectResult>(bad);

        var corrected = ValidRequest();
        corrected.IdempotencyKey = "checkout-attempt-4";
        var good = await controller.Create(corrected);

        Assert.IsType<CreatedAtActionResult>(good);
        Assert.Equal(1, await db.Pos.CountAsync());
    }

    private static PosController.CreatePosRequest ValidRequest() => new()
    {
        InvoiceNo = "IDEM-000001",
        CustomerName = "Idempotency customer",
        Items =
        [
            new PosController.CreatePosLineRequest
            {
                Barcode = "1234567890123",
                Name = "Test item",
                Qty = 1m,
                UnitPrice = 100m,
                VatRate = 0m,
                LineTotal = 100m,
            },
        ],
        Payments = [new PosController.CreatePosPaymentRequest { Method = PosPaymentMethod.Cash, Amount = 100m }],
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
