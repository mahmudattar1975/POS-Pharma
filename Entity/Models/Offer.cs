using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma Offer model (dbo.offers). Like Batch, the live
    // table has no FK to items - ItemId is a plain decimal column.
    [Table("offers")]
    public class Offer
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Column(TypeName = "decimal(8,0)")]
        public decimal ItemId { get; set; }

        [Required, MaxLength(100)]
        public string Type { get; set; } = default!;

        [Column(TypeName = "decimal(6,4)")]
        public decimal? Percent { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal? Value { get; set; }

        public int? BuyQty { get; set; }

        public int? FreeQty { get; set; }

        public DateTime ActiveFrom { get; set; }

        public DateTime ActiveTo { get; set; }

        [Required, MaxLength(100)]
        public string Label { get; set; } = default!;
    }
}
