using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Purchasing party master shared with the React app (its Prisma Vendor model maps the
    // same dbo.CustVendor table): vendors (TypeFlag 1) and business customers (TypeFlag 2).
    // VendorNo is the stable text key stored on items (Item.vendorNo). This table predates
    // this EF model (created by the React server's Prisma migrations) - the migration that
    // adds this entity is guarded so it is a no-op where the table already exists.
    [Table("CustVendor")]
    public class CustVendor
    {
        [Key]
        public int VendorID { get; set; }

        [Required, MaxLength(50)]
        public string VendorNo { get; set; } = default!;

        public int TypeFlag { get; set; }

        [Required, MaxLength(150)]
        public string VendorNameAr { get; set; } = default!;

        [Required, MaxLength(150)]
        public string VendorNameEn { get; set; } = default!;

        [Required, MaxLength(50)]
        public string Phone { get; set; } = default!;

        [MaxLength(50)]
        public string? VatNumber { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal? CreditLimit { get; set; }

        public int? SettlementDays { get; set; }

        public int? VatType { get; set; }

        [MaxLength(50)]
        public string? GlnNo { get; set; }

        public int? BonusDiscountSetNo { get; set; }

        public int? LimitationSetNo { get; set; }

        [MaxLength(2000)]
        public string? Notes { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime? UpdatedAt { get; set; }
    }
}
