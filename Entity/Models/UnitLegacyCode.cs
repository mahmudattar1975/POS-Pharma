using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Old UnitCode values kept as aliases after the sequential-code migration.
    [Table("UnitLegacyCodes")]
    public class UnitLegacyCode
    {
        [Key]
        public int UnitLegacyCodeID { get; set; }

        public int UnitID { get; set; }

        [ForeignKey(nameof(UnitID))]
        public Unit? Unit { get; set; }

        [Required, MaxLength(50)]
        public string LegacyCode { get; set; } = default!;
    }
}
