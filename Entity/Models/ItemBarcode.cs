using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Alias codes for dbo.items (dbo.ItemBarcodes). Deliberately no FK navigation: the
    // live table has no foreign key (ItemId is a plain decimal(8,0) column), matching
    // the React app's raw-SQL alias handling.
    [Table("ItemBarcodes")]
    public class ItemBarcode
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Barcode { get; set; } = default!;

        [Column(TypeName = "decimal(8,0)")]
        public decimal ItemId { get; set; }
    }
}
