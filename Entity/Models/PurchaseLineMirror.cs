using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma PurchaseLineMirror model (dbo.purchase_lines).
    // Id is a SQL-generated NEWID() surrogate (browser line ids are kept in LineIdText).
    [Table("purchase_lines")]
    public class PurchaseLineMirror
    {
        [Key, MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(100)]
        public string LineIdText { get; set; } = default!;

        [Required, MaxLength(100)]
        public string PurchaseInvoiceId { get; set; } = default!;

        [ForeignKey(nameof(PurchaseInvoiceId))]
        public PurchaseInvoiceMirror? PurchaseInvoice { get; set; }

        [Column(TypeName = "decimal(8,0)")]
        public decimal ItemId { get; set; }

        [Required, MaxLength(100)]
        public string ItemIdText { get; set; } = default!;

        [Required, MaxLength(100)]
        public string ItemNameEn { get; set; } = default!;

        [Required, MaxLength(200)]
        public string ItemNameAr { get; set; } = default!;

        [MaxLength(50)]
        public string? BatchNo { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public int Qty { get; set; }

        public int BonusQty { get; set; }

        public int TotalQty { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal UnitPurchasePrice { get; set; }

        [Column(TypeName = "decimal(6,4)")]
        public decimal PurchaseDiscountPercent { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal UnitCostPrice { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal NetExclVat { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal VatAmount { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalInclVat { get; set; }
    }
}
