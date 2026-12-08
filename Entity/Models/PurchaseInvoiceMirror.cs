using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma PurchaseInvoiceMirror model (dbo.purchase_invoices):
    // the central document/payables copy of a purchase invoice posted by a terminal.
    // Purchase returns are rows here too (IsReturn = true + OriginalInvoiceNo) - there is
    // no separate purchase-return table. Stock is NOT moved by this mirror: receiving
    // backups already mirror batch quantities.
    [Table("purchase_invoices")]
    public class PurchaseInvoiceMirror
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(50)]
        public string InvoiceNo { get; set; } = default!;

        [Required, MaxLength(100)]
        public string CompanyId { get; set; } = default!;

        [Required, MaxLength(100)]
        public string BranchId { get; set; } = default!;

        // Composite FK to branches(companyId, id) - configured fluently in AppDbContext
        // (FK_purchase_invoices_branch_company, Restrict).
        public Branch? Branch { get; set; }

        [MaxLength(100)]
        public string? VendorId { get; set; }

        [MaxLength(50)]
        public string? VendorNo { get; set; }

        [Required, MaxLength(100)]
        public string VendorNameEn { get; set; } = default!;

        [Required, MaxLength(200)]
        public string VendorNameAr { get; set; } = default!;

        [Required, MaxLength(100)]
        public string VendorInvoiceNo { get; set; } = default!;

        public int? PartyType { get; set; }

        public bool IsReturn { get; set; }

        [MaxLength(100)]
        public string? OriginalInvoiceNo { get; set; }

        public DateTime Date { get; set; }

        public DateTime? ReceivedAt { get; set; }

        [MaxLength(100)]
        public string? ReceivedBy { get; set; }

        [MaxLength(100)]
        public string? CostCenterId { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal SubtotalExclVat { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalDiscount { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalBonusValue { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal NetExclVat { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalVatAmount { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalInclVat { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public ICollection<PurchaseLineMirror> Lines { get; set; } = new List<PurchaseLineMirror>();
    }
}
