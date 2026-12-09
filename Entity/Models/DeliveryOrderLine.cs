using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma DeliveryOrderLine model (dbo.delivery_order_lines).
    // Id is a SQL NEWID() surrogate; browser item ids are kept in ItemId for traceability.
    [Table("delivery_order_lines")]
    public class DeliveryOrderLine
    {
        [Key, MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(100)]
        public string OrderId { get; set; } = default!;

        [ForeignKey(nameof(OrderId))]
        public DeliveryOrder? Order { get; set; }

        public int LineNo { get; set; }

        [Required, MaxLength(100)]
        public string ItemId { get; set; } = default!;

        [Column(TypeName = "decimal(8,0)")]
        public decimal ItemRowId { get; set; }

        [Required, MaxLength(100)]
        public string ItemNameEn { get; set; } = default!;

        [Required, MaxLength(200)]
        public string ItemNameAr { get; set; } = default!;

        public int Qty { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(6,4)")]
        public decimal VatRate { get; set; }

        [MaxLength(50)]
        public string? BatchNo { get; set; }
    }
}
