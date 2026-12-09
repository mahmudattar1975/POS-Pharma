using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using PharmaApp.Controllers;

namespace PharmaApp.Validation;

public static class CheckoutRequestFingerprint
{
    // Stable SHA-256 of the checkout's business payload. The idempotency key itself is transport
    // metadata, not payload identity. Lists are intentionally order-sensitive: a retry must replay
    // the same invoice, and re-ordered lines/payments are a different request unless normalized by
    // the caller. Numbers are serialized only after ASP.NET has deserialized them to decimal.
    public static string Compute(PosController.CreatePosRequest request)
    {
        var canonical = new
        {
            InvoiceNo = request.InvoiceNo,
            CustomerName = request.CustomerName,
            Items = (request.Items ?? [])
                .Select(item => new
                {
                    item.Barcode,
                    item.Name,
                    item.Qty,
                    item.UnitPrice,
                    item.VatRate,
                    item.LineTotal,
                })
                .ToList(),
            Payments = (request.Payments ?? [])
                .Select(payment => new
                {
                    payment.Method,
                    payment.Amount,
                })
                .ToList(),
        };

        var json = JsonSerializer.Serialize(canonical);
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(json));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
