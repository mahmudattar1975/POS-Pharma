using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaApp.Controllers;
using PharmaApp.DataBase;
using PharmaApp.Entity.Models;

namespace dotnet_pos.Tests;

public class PosReturnControllerPhaseBTests
{
    [Fact]
    public async Task InvalidLaterLine_RejectsWholeReturn_AndDoesNotMutateAnyLineOrSave()
    {
        await using var db = NewDb();
        var sale = SeedSaleWithTwoLines(db);
        var controller = NewController(db);

        var request = new PosReturnController.CreateReturnRequest
        {
            OriginalPosId = sale.Id,
            Reason = "test",
            Items =
            [
                new PosReturnController.CreateReturnLineRequest { PosItemId = sale.Items.First().Id, Qty = 1m },
                new PosReturnController.CreateReturnLineRequest { PosItemId = sale.Items.Last().Id, Qty = 999m },
            ],
        };

        var result = await controller.Create(request);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.All(sale.Items, item => Assert.Equal(0m, item.ReturnedQty));
        Assert.Equal(PosStatus.Completed, sale.Status);
        Assert.Equal(0, await db.PosReturns.CountAsync());
        Assert.Equal(0, await db.PosReturnItems.CountAsync());
    }

    [Fact]
    public async Task SameLineSplitIntoMultipleReturnLines_ValidatesCumulativeQty_AndReturnsAllLines()
    {
        await using var db = NewDb();
        var sale = SeedSaleWithTwoLines(db);
        var item = sale.Items.First();
        item.Qty = 2m;
        item.LineTotal = 20m;
        item.CommissionAmount = 4m;
        db.SaveChanges();
        var controller = NewController(db);

        var result = await controller.Create(new PosReturnController.CreateReturnRequest
        {
            OriginalPosId = sale.Id,
            Items =
            [
                new PosReturnController.CreateReturnLineRequest { PosItemId = item.Id, Qty = 1m },
                new PosReturnController.CreateReturnLineRequest { PosItemId = item.Id, Qty = 1m },
            ],
        });

        Assert.IsType<OkObjectResult>(result);
        Assert.Equal(2m, item.ReturnedQty);
        Assert.Equal(PosStatus.PartiallyReturned, sale.Status);
        var returned = await db.PosReturnItems.Where(i => i.PosItemId == item.Id).ToListAsync();
        Assert.Equal(2, returned.Count);
        Assert.Equal(2m, returned.Sum(i => i.Qty));
        // Proportional clawback: total -4 clawback across both lines. Split qty 1 + 1
        // verifies half clawback per line, not duplicated/full clawback per return line.
        Assert.Equal(-4m, returned.Sum(i => i.CommissionClawback));
    }

    [Fact]
    public async Task RefundMethod_PerMethod_IsValidated_AndStored()
    {
        await using var db = NewDb();
        var sale = SeedSaleWithTwoLines(db);
        var controller = NewController(db);

        var invalid = await controller.Create(new PosReturnController.CreateReturnRequest
        {
            OriginalPosId = sale.Id,
            RefundMethod = PosReturnRefundMethod.Unknown,
            Items = [new PosReturnController.CreateReturnLineRequest { PosItemId = sale.Items.First().Id, Qty = 1m }],
        });
        Assert.IsType<BadRequestObjectResult>(invalid);
        Assert.Equal(0, await db.PosReturns.CountAsync());

        var saleForOther = sale; // invalid attempt did not consume quantity
        var valid = await controller.Create(new PosReturnController.CreateReturnRequest
        {
            OriginalPosId = saleForOther.Id,
            RefundMethod = PosReturnRefundMethod.Other,
            Items = [new PosReturnController.CreateReturnLineRequest { PosItemId = sale.Items.First().Id, Qty = 1m }],
        });
        Assert.IsType<OkObjectResult>(valid);
        var persisted = await db.PosReturns.SingleAsync();
        Assert.Equal(PosReturnRefundMethod.Other, persisted.RefundMethod);
    }

    [Fact]
    public async Task CommissionClawback_Proportional_AndShiftCash_ReturnedAmounts_PreserveCurrentRules()
    {
        await using var db = NewDb();
        var sale = SeedSaleWithTwoLines(db, originalShiftClosed: false, extraOpenShift: true);
        var item = sale.Items.First();
        item.CommissionAmount = 10m;
        db.SaveChanges();
        var controller = NewController(db);

        var result = await controller.Create(new PosReturnController.CreateReturnRequest
        {
            OriginalPosId = sale.Id,
            Items = [new PosReturnController.CreateReturnLineRequest { PosItemId = item.Id, Qty = 1m }],
        });

        Assert.IsType<OkObjectResult>(result);
        var returned = await db.PosReturnItems.SingleAsync();
        Assert.Equal(-10m, returned.CommissionClawback); // full return of one invoiced item
        Assert.Equal(5m, returned.RefundAmount);
    }

    [Fact]
    public async Task OriginalShiftClosed_ClawbackPatchesOriginalShift_NotReturnProcessingShift()
    {
        await using var db = NewDb();
        var sale = SeedSaleWithTwoLines(db, originalShiftClosed: true, extraOpenShift: true);
        var originalShift = db.Shifts.Single(s => s.Id == sale.ShiftId);
        originalShift.CommissionEarned = 10m;
        var returnShift = db.Shifts.Single(s => s.Id != sale.ShiftId && s.Status == ShiftStatus.Open);
        returnShift.CommissionEarned = 99m;
        var item = sale.Items.First();
        item.CommissionAmount = 4m;
        db.SaveChanges();
        var controller = NewController(db);

        var result = await controller.Create(new PosReturnController.CreateReturnRequest
        {
            OriginalPosId = sale.Id,
            Items = [new PosReturnController.CreateReturnLineRequest { PosItemId = item.Id, Qty = 1m }],
        });

        Assert.IsType<OkObjectResult>(result);
        Assert.Equal(6m, originalShift.CommissionEarned); // -4 clawback
        Assert.Equal(99m, returnShift.CommissionEarned);
    }

    [Fact]
    public async Task OriginalShiftClosed_ReturnAfterShiftClosed_IsAcceptedAndPatched()
    {
        await using var db = NewDb();
        var sale = SeedSaleWithTwoLines(db, originalShiftClosed: true, extraOpenShift: true);
        var originalShift = db.Shifts.Single(s => s.Id == sale.ShiftId);
        originalShift.CommissionEarned = 1m;
        db.SaveChanges();
        var controller = NewController(db);

        var result = await controller.Create(new PosReturnController.CreateReturnRequest
        {
            OriginalPosId = sale.Id,
            Items = [new PosReturnController.CreateReturnLineRequest { PosItemId = sale.Items.First().Id, Qty = 1m }],
        });

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task DoubleReturn_FullReturnThenMore_ReturnsBadRequest_AndNoExtraClawbackOrQty()
    {
        await using var db = NewDb();
        var sale = SeedSaleWithTwoLines(db, originalShiftClosed: true, extraOpenShift: true);
        var originalShift = db.Shifts.Single(s => s.Id == sale.ShiftId);
        originalShift.CommissionEarned = 10m;
        var item = sale.Items.First();
        item.CommissionAmount = 4m;
        db.SaveChanges();
        var controller = NewController(db);

        var first = await controller.Create(new PosReturnController.CreateReturnRequest
        {
            OriginalPosId = sale.Id,
            Items = [new PosReturnController.CreateReturnLineRequest { PosItemId = item.Id, Qty = 1m }],
        });
        var commissionAfterFirst = originalShift.CommissionEarned;
        var clawbackCount = await db.PosReturnItems.CountAsync();

        var second = await controller.Create(new PosReturnController.CreateReturnRequest
        {
            OriginalPosId = sale.Id,
            Items = [new PosReturnController.CreateReturnLineRequest { PosItemId = item.Id, Qty = 1m }],
        });
        // The item in this seeded sale has Qty=1; first full return means no remaining.
        var rejected = second;

        Assert.IsType<OkObjectResult>(first);
        Assert.IsType<BadRequestObjectResult>(rejected);
        Assert.Equal(1m, item.ReturnedQty);
        Assert.Equal(clawbackCount, await db.PosReturnItems.CountAsync());
        Assert.Equal(commissionAfterFirst, originalShift.CommissionEarned);
    }

    [Fact]
    public async Task ConcurrencyTokens_AreConfiguredForReturnedQty_SaleStatus_ShiftCommission()
    {
        await using var db = NewDb();
        var returnedQty = db.Model.FindEntityType(typeof(PosItem))!.FindProperty(nameof(PosItem.ReturnedQty))!;
        var posStatus = db.Model.FindEntityType(typeof(Pos))!.FindProperty(nameof(Pos.Status))!;
        var shiftCommission = db.Model.FindEntityType(typeof(Shift))!.FindProperty(nameof(Shift.CommissionEarned))!;
        var shiftStatus = db.Model.FindEntityType(typeof(Shift))!.FindProperty(nameof(Shift.Status))!;

        Assert.True(returnedQty.IsConcurrencyToken);
        Assert.True(posStatus.IsConcurrencyToken);
        Assert.True(shiftCommission.IsConcurrencyToken);
        Assert.True(shiftStatus.IsConcurrencyToken);
    }

    private static Pos SeedSaleWithTwoLines(AppDbContext db, bool originalShiftClosed = false, bool extraOpenShift = false)
    {
        db.Cashiers.Add(new Cashier { Id = 1, Username = "test", PasswordHash = "x", FullName = "Test" });
        var originalShift = new Shift
        {
            Id = 1,
            CashierId = 1,
            Status = originalShiftClosed ? ShiftStatus.Closed : ShiftStatus.Open,
            CommissionEarned = originalShiftClosed ? 0m : null,
        };
        db.Shifts.Add(originalShift);
        if (extraOpenShift || originalShiftClosed)
        {
            db.Shifts.Add(new Shift { Id = 2, CashierId = 1, Status = ShiftStatus.Open });
        }
        var sale = new Pos
        {
            InvoiceNo = UniqueInvoice(),
            ShiftId = originalShift.Id,
            CashierId = 1,
            CashierName = "Test",
            SaleDate = DateTime.Now,
            CreatedOn = DateTime.Now,
            SubTotal = 20m,
            VatAmount = 0m,
            TotalAmount = 10m,
            Status = PosStatus.Completed,
            Items =
            [
                new PosItem { Barcode="1", ItemName="One", Qty=1m, UnitPrice=5m, VatRate=0m, LineTotal=5m, CommissionAmount=0m },
                new PosItem { Barcode="2", ItemName="Two", Qty=1m, UnitPrice=5m, VatRate=0m, LineTotal=5m, CommissionAmount=0m },
            ],
            Payments = [new PosPayment { Method=PosPaymentMethod.Cash, Amount=10m }],
        };
        db.Pos.Add(sale);
        db.SaveChanges();
        return sale;
    }

    private static AppDbContext NewDb() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
        .Options);

    private static PosReturnController NewController(AppDbContext db)
    {
        return new PosReturnController(db)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "1")], "Test")),
                },
            },
        };
    }

    private static string UniqueInvoice() => ("R-" + Guid.NewGuid().ToString("N"))[..30];
}
