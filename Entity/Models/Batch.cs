using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma Batch model (dbo.batches): branch/company-owned
    // stock. Deliberately no Item navigation/FK - the live table has no foreign key to
    // items (itemId is a plain decimal column used for lookups only).
    [Table("batches")]
    public class Batch
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(100)]
        public string BranchId { get; set; } = default!;

        [Required, MaxLength(100)]
        public string CompanyId { get; set; } = default!;

        [Column(TypeName = "decimal(8,0)")]
        public decimal ItemId { get; set; }

        [Required, MaxLength(50)]
        public string BatchNo { get; set; } = default!;

        public DateTime ExpiryDate { get; set; }

        public DateTime ReceivedDate { get; set; }

        public int QtyOnHand { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal PurchasePrice { get; set; }

        [Column(TypeName = "decimal(6,4)")]
        public decimal PurchaseDiscountPercent { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal CostPrice { get; set; }

        [MaxLength(100)]
        public string? Gtin { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal? SalePriceOverride { get; set; }
    }
}
