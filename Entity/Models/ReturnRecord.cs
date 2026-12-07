using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma ReturnRecord model (dbo.return_records).
    [Table("return_records")]
    public class ReturnRecord
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(50)]
        public string ReturnNo { get; set; } = default!;

        [Required, MaxLength(100)]
        public string BranchId { get; set; } = default!;

        [Required, MaxLength(100)]
        public string CompanyId { get; set; } = default!;

        public DateTime Date { get; set; }

        [Required, MaxLength(100)]
        public string OriginalInvoiceId { get; set; } = default!;

        [ForeignKey(nameof(OriginalInvoiceId))]
        public Sale? Sale { get; set; }

        [Required, MaxLength(50)]
        public string OriginalInvoiceNo { get; set; } = default!;

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalRefund { get; set; }

        [Required, MaxLength(100)]
        public string Reason { get; set; } = default!;

        public ICollection<ReturnLine> Lines { get; set; } = new List<ReturnLine>();
    }
}
