using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Brand master (dbo.BrandMaster). BrandMaster has no live rows yet (no brand values
    // exist in the catalogue) but the table and FK are part of the shared schema.
    [Table("BrandMaster")]
    public class Brand
    {
        [Key]
        public int BrandID { get; set; }

        [Required, MaxLength(50)]
        public string BrandCode { get; set; } = default!;

        [Required, MaxLength(150)]
        public string BrandNameEn { get; set; } = default!;

        [Required, MaxLength(150)]
        public string BrandNameAr { get; set; } = default!;

        public int? ManufacturerID { get; set; }

        [ForeignKey(nameof(ManufacturerID))]
        public Manufacturer? Manufacturer { get; set; }

        [MaxLength(100)]
        public string? CountryOfOrigin { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
