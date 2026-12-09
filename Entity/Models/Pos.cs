using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    public enum PosStatus
    {
        Completed = 1,
        Returned = 2,
        PartiallyReturned = 3,
        Voided = 4
    }

    public enum PosPaymentMethod
    {
        Cash = 1,
        Card = 2,
        Insurance = 3,
        Points = 4,
        // Any non-standard tender the POS frontend's "Other" row represents (store credit note,
        // gift certificate, etc.). Not cash, so ShiftController's expected-cash reconciliation
        // correctly ignores it - same treatment Points gets. Numeric value must stay in sync with
        // Pharmacy-App's src/types/pos.ts POS_PAYMENT_METHOD.
        Other = 5
    }

    [Table("pos")]
    public class Pos
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(30)]
        public string InvoiceNo { get; set; } = default!;

        // Optional caller-provided retry key for POST /Pos/Create. Null keeps legacy callers;
        // non-null values are unique at the database level. RequestHash detects same-key reuse
        // with a different payload. InvoiceNo itself is intentionally not unique - real shared
        // databases contain legitimate historical duplicates.
        [MaxLength(200)]
        public string? IdempotencyKey { get; set; }

        [MaxLength(64)]
        public string? RequestHash { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.Now;

        [ForeignKey(nameof(Cashier))]
        public int CashierId { get; set; }
        public Cashier? Cashier { get; set; }

        [ForeignKey(nameof(Shift))]
        public int ShiftId { get; set; }
        public Shift? Shift { get; set; }

        // Snapshot of the cashier's name at time of sale - reports stay accurate even if a
        // cashier's FullName is edited later, same reasoning as PosItem.ItemName below.
        [MaxLength(100)]
        public string? CashierName { get; set; }

        [MaxLength(100)]
        public string? CustomerName { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public PosPaymentMethod PaymentMethod { get; set; } = PosPaymentMethod.Cash;

        [System.ComponentModel.DataAnnotations.ConcurrencyCheck]
        public PosStatus Status { get; set; } = PosStatus.Completed;

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public ICollection<PosItem> Items { get; set; } = new List<PosItem>();
        public ICollection<PosPayment> Payments { get; set; } = new List<PosPayment>();
    }
}
