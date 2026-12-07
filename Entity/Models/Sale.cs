using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma Sale model (dbo.sales) - the React app owns this
    // table and its writes; this entity exists so the dotnet-pos EF model covers the
    // whole shared database. Columns match the live table exactly (the Prisma-only
    // totalIncentive* fields have no columns yet and are intentionally absent).
    [Table("sales")]
    public class Sale
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(50)]
        public string InvoiceNo { get; set; } = default!;

        [Required, MaxLength(100)]
        public string BranchId { get; set; } = default!;

        [Required, MaxLength(100)]
        public string CompanyId { get; set; } = default!;

        [Required, MaxLength(100)]
        public string InvoiceType { get; set; } = default!;

        public DateTime Date { get; set; }

        public DateTime CreatedAt { get; set; }

        [MaxLength(100)]
        public string? CustomerId { get; set; }

        [MaxLength(100)]
        public string? CustomerNameAr { get; set; }

        [MaxLength(100)]
        public string? CustomerNameEn { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal SubtotalExclVat { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalDiscount { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalVatAmount { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalInclVat { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string ZatcaQrBase64 { get; set; } = default!;

        [Required, MaxLength(100)]
        public string ZatcaStatus { get; set; } = default!;

        [Required, MaxLength(100)]
        public string Status { get; set; } = default!;

        [Required, MaxLength(100)]
        public string CashierName { get; set; } = default!;

        public int? PointsEarned { get; set; }

        public int? PointsRedeemed { get; set; }

        public int? PointsEarnedClawedBack { get; set; }

        public int? PointsRedeemedRefunded { get; set; }

        [MaxLength(100)]
        public string? PrescriptionSource { get; set; }

        [MaxLength(50)]
        public string? PrescriptionWasfatyRefNo { get; set; }

        [MaxLength(100)]
        public string? PrescriberName { get; set; }

        [MaxLength(100)]
        public string? PrescriberId { get; set; }

        [MaxLength(100)]
        public string? PrescriptionId { get; set; }

        public DateTime? PrescriptionDate { get; set; }

        [MaxLength(100)]
        public string? PatientNationalId { get; set; }

        public ICollection<SaleLine> Lines { get; set; } = new List<SaleLine>();

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        public ICollection<ReturnRecord> Returns { get; set; } = new List<ReturnRecord>();
    }
}
