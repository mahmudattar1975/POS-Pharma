using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma SaleLine model (dbo.sale_lines). The Prisma-only
    // incentiveType/incentiveRate/incentiveAmount fields have no columns yet.
    [Table("sale_lines")]
    public class SaleLine
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(100)]
        public string SaleId { get; set; } = default!;

        [ForeignKey(nameof(SaleId))]
        public Sale? Sale { get; set; }

        [Column(TypeName = "decimal(8,0)")]
        public decimal ItemId { get; set; }

        [Required, MaxLength(100)]
        public string ItemNameAr { get; set; } = default!;

        [Required, MaxLength(100)]
        public string ItemNameEn { get; set; } = default!;

        [Required, MaxLength(100)]
        public string BatchId { get; set; } = default!;

        [Required, MaxLength(50)]
        public string BatchNo { get; set; } = default!;

        public DateTime ExpiryDate { get; set; }

        public int Qty { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(6,4)")]
        public decimal VatRate { get; set; }

        [MaxLength(100)]
        public string? OfferLabel { get; set; }

        [MaxLength(100)]
        public string? ManualDiscountType { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal? ManualDiscountValue { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal NetExclVat { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal VatAmount { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalInclVat { get; set; }

        public int ReturnedQty { get; set; }

        [MaxLength(100)]
        public string? ControlledStatus { get; set; }

        [MaxLength(14)]
        public string? Gtin { get; set; }
    }
}
