using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma StockTransferLine model (dbo.stock_transfer_lines).
    // Id is client-generated (Prisma uuid()) - the column has no database default.
    // ItemId is the browser item id (traceability); ItemRowId is the numeric dbo.items
    // row the SQL batch movement uses. Unique per (TransferId, LineNo), configured
    // fluently in AppDbContext.
    [Table("stock_transfer_lines")]
    public class StockTransferLine
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(100)]
        public string TransferId { get; set; } = default!;

        [ForeignKey(nameof(TransferId))]
        public StockTransfer? Transfer { get; set; }

        public int LineNo { get; set; }

        [Required, MaxLength(100)]
        public string ItemId { get; set; } = default!;

        [Column(TypeName = "decimal(8,0)")]
        public decimal ItemRowId { get; set; }

        [Required, MaxLength(100)]
        public string ItemNameEn { get; set; } = default!;

        [Required, MaxLength(200)]
        public string ItemNameAr { get; set; } = default!;

        [Required, MaxLength(50)]
        public string BatchNo { get; set; } = default!;

        public int Qty { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal? UnitCost { get; set; }
    }
}
