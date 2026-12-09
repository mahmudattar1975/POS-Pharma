using PharmaApp.Validation;

namespace dotnet_pos.Tests;

public class CheckoutRequestFingerprintTests
{
    [Fact]
    public void SameBusinessPayload_ProducesSameHash()
    {
        var a = Request();
        var b = Request();

        Assert.Equal(CheckoutRequestFingerprint.Compute(a), CheckoutRequestFingerprint.Compute(b));
    }

    [Fact]
    public void IdempotencyKey_DoesNotChangeHash()
    {
        var a = Request();
        var b = Request();
        b.IdempotencyKey = "checkout-retry-1";
        a.IdempotencyKey = "checkout-retry-1"; // property exists; value irrelevant to payload identity
        a.IdempotencyKey = null;
        b.IdempotencyKey = "different-key";

        Assert.Equal(CheckoutRequestFingerprint.Compute(a), CheckoutRequestFingerprint.Compute(b));
    }

    [Theory]
    [InlineData("invoice")]
    [InlineData("customer")]
    [InlineData("barcode")]
    [InlineData("qty")]
    [InlineData("unitPrice")]
    [InlineData("vatRate")]
    [InlineData("lineTotal")]
    [InlineData("paymentMethod")]
    [InlineData("paymentAmount")]
    public void AnyBusinessPayloadChange_ProducesDifferentHash(string change)
    {
        var original = Request();
        var changed = Request();

        switch (change)
        {
            case "invoice": changed.InvoiceNo = "OTHER-1"; break;
            case "customer": changed.CustomerName = "Other"; break;
            case "barcode": changed.Items[0].Barcode = "999"; break;
            case "qty": changed.Items[0].Qty += 1m; break;
            case "unitPrice": changed.Items[0].UnitPrice += 1m; break;
            case "vatRate": changed.Items[0].VatRate += 0.01m; break;
            case "lineTotal": changed.Items[0].LineTotal += 1m; break;
            case "paymentMethod": changed.Payments[0].Method = PharmaApp.Entity.Models.PosPaymentMethod.Card; break;
            case "paymentAmount": changed.Payments[0].Amount += 1m; break;
        }

        Assert.NotEqual(CheckoutRequestFingerprint.Compute(original), CheckoutRequestFingerprint.Compute(changed));
    }

    private static PharmaApp.Controllers.PosController.CreatePosRequest Request() => new()
    {
        InvoiceNo = "SIM-1",
        CustomerName = "Customer",
        Items =
        [
            new PharmaApp.Controllers.PosController.CreatePosLineRequest
            {
                Barcode = "123",
                Name = "Item",
                Qty = 1m,
                UnitPrice = 100m,
                VatRate = 0m,
                LineTotal = 100m,
            },
        ],
        Payments = [new PharmaApp.Controllers.PosController.CreatePosPaymentRequest { Method = PharmaApp.Entity.Models.PosPaymentMethod.Cash, Amount = 100m }],
    };
}
