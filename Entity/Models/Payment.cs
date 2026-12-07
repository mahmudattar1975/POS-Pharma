using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma Payment model (dbo.payments): how a backed-up
    // React sale was paid. Distinct from this app's own PosPayment till tender table.
    [Table("payments")]
    public class Payment
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(100)]
        public string SaleId { get; set; } = default!;

        [ForeignKey(nameof(SaleId))]
        public Sale? Sale { get; set; }

        [Required, MaxLength(100)]
        public string Method { get; set; } = default!;

        [Column(TypeName = "decimal(12,3)")]
        public decimal Amount { get; set; }

        [MaxLength(100)]
        public string? CardNetwork { get; set; }

        [MaxLength(100)]
        public string? InsuranceCompany { get; set; }

        [MaxLength(50)]
        public string? InsuranceApprovalCode { get; set; }
    }
}
