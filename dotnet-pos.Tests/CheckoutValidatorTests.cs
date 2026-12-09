using PharmaApp.Entity.Models;
using PharmaApp.Validation;

namespace dotnet_pos.Tests;

public class CheckoutValidatorTests
{
    // ---------- PaymentCoverage ----------
    [Fact]
    public void PaymentCoverage_EqualSinglePayment_IsValid()
    {
        var error = CheckoutValidator.ValidatePaymentCoverage(100m, [P(100m, PosPaymentMethod.Cash)]);
        Assert.Null(error);
    }

    [Fact]
    public void PaymentCoverage_EqualSplitPayments_IsValid()
    {
        var error = CheckoutValidator.ValidatePaymentCoverage(100m,
        [
            P(30m, PosPaymentMethod.Cash),
            P(20m, PosPaymentMethod.Card),
            P(20m, PosPaymentMethod.Insurance),
            P(15m, PosPaymentMethod.Points),
            P(15m, PosPaymentMethod.Other), // includes Wasfaty-as-Other at the POS boundary
        ]);
        Assert.Null(error);
    }

    [Fact]
    public void PaymentCoverage_CentsAreMatchedExactly()
    {
        Assert.Null(CheckoutValidator.ValidatePaymentCoverage(90.01m, [P(90.01m, PosPaymentMethod.Cash)]));
        Assert.Null(CheckoutValidator.ValidatePaymentCoverage(90.01m,
            [P(45.01m, PosPaymentMethod.Cash), P(45.00m, PosPaymentMethod.Card)]));
    }

    [Theory]
    [InlineData(99.99)]   // underpaid by one halala
    [InlineData(100.01)]  // overpaid by one halala
    [InlineData(99.98)]
    [InlineData(100.02)]
    [InlineData(99.00)]
    [InlineData(101.00)]
    [InlineData(0)]
    public void PaymentCoverage_SumMustEqualTotal(double paid)
    {
        var error = CheckoutValidator.ValidatePaymentCoverage(100m, [P((decimal)paid, PosPaymentMethod.Cash)]);
        Assert.NotNull(error);
    }

    [Fact]
    public void PaymentCoverage_SplitWithWrongSum_IsRejected()
    {
        var error = CheckoutValidator.ValidatePaymentCoverage(100m,
        [
            P(30m, PosPaymentMethod.Cash),
            P(30m, PosPaymentMethod.Card),
            P(30m, PosPaymentMethod.Insurance),
        ]);
        Assert.NotNull(error);
    }

    [Fact]
    public void PaymentCoverage_EmptyPayments_ValidOnlyWhenTotalIsZero()
    {
        Assert.Null(CheckoutValidator.ValidatePaymentCoverage(0m, []));
        Assert.NotNull(CheckoutValidator.ValidatePaymentCoverage(0.01m, []));
        Assert.NotNull(CheckoutValidator.ValidatePaymentCoverage(100m, []));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void PaymentCoverage_PaymentAmountMustBePositive(double amount)
    {
        var error = CheckoutValidator.ValidatePaymentCoverage(100m, [P((decimal)amount, PosPaymentMethod.Cash)]);
        Assert.NotNull(error);
    }

    [Fact]
    public void PaymentCoverage_TotalAmountCannotBeNegative()
    {
        Assert.NotNull(CheckoutValidator.ValidatePaymentCoverage(-1m, [P(1m, PosPaymentMethod.Cash)]));
    }

    [Fact]
    public void PaymentCoverage_PaymentMethodMustBeDefined()
    {
        var error = CheckoutValidator.ValidatePaymentCoverage(100m, [P(100m, (PosPaymentMethod)999)]);
        Assert.NotNull(error);
    }

    // ---------- InvoiceMath ----------
    [Fact]
    public void InvoiceMath_ValidSale_IsAccepted()
    {
        Assert.Null(CheckoutValidator.ValidateCompletedSale(ValidSale()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.001)]
    public void InvoiceMath_QuantityMustBePositive(double qty)
    {
        var sale = ValidSale();
        var line = sale.Items.Single();
        line.Qty = (decimal)qty;
        Assert.NotNull(CheckoutValidator.ValidateCompletedSale(sale));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public void InvoiceMath_UnitPriceCannotBeNegative(double unitPrice)
    {
        var sale = ValidSale();
        sale.Items.Single().UnitPrice = (decimal)unitPrice;
        Assert.NotNull(CheckoutValidator.ValidateCompletedSale(sale));
    }

    [Fact]
    public void InvoiceMath_VatRateCannotBeNegative()
    {
        var sale = ValidSale();
        sale.Items.Single().VatRate = -0.01m;
        Assert.NotNull(CheckoutValidator.ValidateCompletedSale(sale));
    }

    [Fact]
    public void InvoiceMath_LineTotalCannotBeNegative()
    {
        var sale = ValidSale();
        sale.Items.Single().LineTotal = -0.01m;
        // Keep invoice/payment matching the (invalid) negative line; still must reject.
        sale.TotalAmount = -0.01m;
        sale.Payments.Single().Amount = -0.01m;
        Assert.NotNull(CheckoutValidator.ValidateCompletedSale(sale));
    }

    [Fact]
    public void InvoiceMath_BarcodeIsRequired()
    {
        var sale = ValidSale();
        sale.Items.Single().Barcode = " ";
        Assert.NotNull(CheckoutValidator.ValidateCompletedSale(sale));
    }

    [Fact]
    public void InvoiceMath_EmptyItemName_DoesNotCrashValidation()
    {
        var sale = ValidSale();
        sale.Items.Single().ItemName = "";
        // Name emptiness is a display concern; it must not crash checkout validation.
        Assert.Null(CheckoutValidator.ValidateCompletedSale(sale));
    }

    [Fact]
    public void InvoiceMath_TotalAmountMustEqualSumOfLineTotals()
    {
        var sale = ValidSale();
        sale.TotalAmount = 99.99m; // payment still 100; both mismatches must reject
        Assert.NotNull(CheckoutValidator.ValidateCompletedSale(sale));

        sale = ValidSale();
        sale.Items.Single().LineTotal = 50m;
        sale.TotalAmount = 100m;
        sale.Payments.Single().Amount = 100m;
        Assert.NotNull(CheckoutValidator.ValidateCompletedSale(sale));
    }

    [Fact]
    public void InvoiceMath_PaymentCoverageMustMatchTotal()
    {
        var sale = ValidSale();
        sale.Payments.Single().Amount = 99.99m;
        Assert.NotNull(CheckoutValidator.ValidateCompletedSale(sale));
    }

    [Fact]
    public void InvoiceMath_SubtotalPlusVatRoundingDrift_DoesNotRejectSale()
    {
        // Real persisted invoices contain +/-0.01/+/-0.02 drift between SubTotal + VatAmount
        // and TotalAmount. The payable checks are sum(LineTotal) + sum(Payments), not unsafe
        // reconstruction from a rounded per-unit price. See live invoices SIM-000012 etc.
        var sale = ValidSale(90.01m, 90.01m);
        var line = sale.Items.Single();
        line.UnitPrice = 82.97m;
        line.VatRate = 0.15m;
        sale.SubTotal = 82.97m;
        sale.VatAmount = 7.05m; // 82.97 + 7.05 = 90.02, while TotalAmount is 90.01

        Assert.Null(CheckoutValidator.ValidateCompletedSale(sale));
    }

    [Fact]
    public void InvoiceMath_EmptyItemsOrPaymentsAreRejectedForPositiveSale()
    {
        var sale = ValidSale();
        sale.Items.Clear();
        sale.TotalAmount = 0m;
        sale.Payments.Single().Amount = 1m;
        Assert.NotNull(CheckoutValidator.ValidateCompletedSale(sale));

        sale = ValidSale();
        sale.Payments.Clear();
        Assert.NotNull(CheckoutValidator.ValidateCompletedSale(sale));
    }

    // ---------- helpers ----------
    private static CheckoutPayment P(decimal amount, PosPaymentMethod method) => new(amount, method);

    private static Pos ValidSale(decimal lineTotal = 100m, decimal paid = 100m) => new()
    {
        InvoiceNo = "TEST-000001",
        TotalAmount = lineTotal,
        SubTotal = lineTotal,
        VatAmount = 0m,
        Items =
        [
            new PosItem
            {
                Barcode = "1234567890123",
                ItemName = "Test item",
                Qty = 1m,
                UnitPrice = lineTotal,
                VatRate = 0m,
                LineTotal = lineTotal,
            },
        ],
        Payments = [new PosPayment { Method = PosPaymentMethod.Cash, Amount = paid }],
    };
}
