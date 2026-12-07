using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Old numeric CompanyNo values kept as aliases after the sequential-code migration, so
    // items/imports written before the rename still resolve to the same manufacturer.
    [Table("ManufacturerLegacyCodes")]
    public class ManufacturerLegacyCode
    {
        [Key]
        public int ManufacturerLegacyCodeID { get; set; }

        [ForeignKey(nameof(Manufacturer))]
        public int ManufacturerID { get; set; }
        public Manufacturer? Manufacturer { get; set; }

        [Required, MaxLength(50)]
        public string LegacyCode { get; set; } = default!;
    }
}
