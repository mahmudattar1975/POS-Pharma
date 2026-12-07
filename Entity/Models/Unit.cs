using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Unit-of-measure master (dbo.Units). Seeded codes follow the sequential UNT-001 rule;
    // legacy POS/ERP codes such as BUTTL stay valid through UnitLegacyCodes.
    [Table("Units")]
    public class Unit
    {
        [Key]
        public int UnitID { get; set; }

        [Required, MaxLength(50)]
        public string UnitCode { get; set; } = default!;

        [Required, MaxLength(150)]
        public string UnitNameAr { get; set; } = default!;

        [Required, MaxLength(150)]
        public string UnitNameEn { get; set; } = default!;

        public bool IsActive { get; set; } = true;

        public ICollection<UnitLegacyCode> LegacyCodes { get; set; } = new List<UnitLegacyCode>();
    }
}
