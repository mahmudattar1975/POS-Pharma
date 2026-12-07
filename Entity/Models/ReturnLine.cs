using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma ReturnLine model (dbo.return_lines).
    [Table("return_lines")]
    public class ReturnLine
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(100)]
        public string ReturnRecordId { get; set; } = default!;

        [ForeignKey(nameof(ReturnRecordId))]
        public ReturnRecord? ReturnRecord { get; set; }

        [Required, MaxLength(100)]
        public string SaleLineId { get; set; } = default!;

        [Required, MaxLength(100)]
        public string ItemNameEn { get; set; } = default!;

        public int Qty { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal RefundAmount { get; set; }
    }
}
