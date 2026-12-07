using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Shelf/store location master (dbo.Locations) for the Item Master dropdown. Items
    // store the location name as app-level text; there is no location column on items.
    [Table("Locations")]
    public class Location
    {
        [Key]
        public int LocationID { get; set; }

        [Required, MaxLength(50)]
        public string LocationCode { get; set; } = default!;

        [Required, MaxLength(150)]
        public string LocationNameAr { get; set; } = default!;

        [Required, MaxLength(150)]
        public string LocationNameEn { get; set; } = default!;

        public bool IsActive { get; set; } = true;
    }
}
