using PharmaApp.Entity.Models;

namespace PharmaApp.Validation;

// One tender leg in the checkout-integrity checks. PosPayment has more infrastructure (Id/Pos
// navigation); this DTO keeps the validator pure and testable.
public sealed record CheckoutPayment(decimal Amount, PosPaymentMethod Method);

public static class CheckoutValidator
{
    // Currency in this POS is SAR halala (2dp). Real persisted invoices match payments and line
    // totals exactly; the small tolerance protects harmless serialization pennies without allowing
    // a real one-halala short/overpay. Deliberately NOT used for SubTotal + VatAmount: per-unit
    // VAT rounding can legitimately drift by a halala, and Pos.TotalAmount's payable checks are
    // sum(LineTotal) + sum(Payments).
    public const decimal CurrencyTolerance = 0.005m;

    public static string? ValidatePaymentCoverage(decimal totalAmount, IReadOnlyList<CheckoutPayment> payments)
    {
        if (totalAmount < 0m)
            return "Invoice total cannot be negative.";

        payments ??= Array.Empty<CheckoutPayment>();

        decimal paid = 0m;
        foreach (var payment in payments)
        {
            if (!Enum.IsDefined(typeof(PosPaymentMethod), payment.Method))
                return "Payment method is invalid.";
            if (payment.Amount <= 0m)
                return "Each payment must have an amount greater than zero.";

            paid += payment.Amount;
        }

        if (Math.Abs(paid - totalAmount) > CurrencyTolerance)
            return $"Payments total {paid:0.00} does not match invoice total {totalAmount:0.00}.";

        return null;
    }

    public static string? ValidateCompletedSale(Pos sale)
    {
        if (sale.Items == null || sale.Items.Count == 0)
            return "A POS sale needs at least one item.";
        if (sale.Payments == null || sale.Payments.Count == 0)
            return "A POS sale needs at least one payment.";
        if (sale.TotalAmount < 0m)
            return "Invoice total cannot be negative.";

        decimal sumLineTotal = 0m;
        foreach (var item in sale.Items)
        {
            var name = item.ItemName ?? string.Empty;
            if (item.Qty <= 0m)
                return $"Item '{name}': quantity must be greater than zero.";
            if (string.IsNullOrWhiteSpace(item.Barcode))
                return $"Item '{name}' has no barcode to match against the commission list.";
            if (item.UnitPrice < 0m)
                return $"Item '{name}': unit price cannot be negative.";
            if (item.VatRate < 0m)
                return $"Item '{name}': VAT rate cannot be negative.";
            if (item.LineTotal < 0m)
                return $"Item '{name}': line total cannot be negative.";

            sumLineTotal += item.LineTotal;
        }

        if (Math.Abs(sale.TotalAmount - sumLineTotal) > CurrencyTolerance)
            return $"Invoice total {sale.TotalAmount:0.00} does not match sum of line totals {sumLineTotal:0.00}.";

        var payments = sale.Payments
            .Select(payment => new CheckoutPayment(payment.Amount, payment.Method))
            .ToList();

        return ValidatePaymentCoverage(sale.TotalAmount, payments);
    }
}
