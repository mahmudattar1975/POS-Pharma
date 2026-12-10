using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Permission catalogue (dbo.permissions): one row per "module.action" code, seeded
    // from the code constants on both servers (Pharmacy-App migration 20261210170000 is
    // the seed authority; server/src/auth/permissions.ts mirrors the code list).
    [Table("permissions")]
    public class Permission
    {
        [Key, MaxLength(80)]
        public string Code { get; set; } = default!;

        [Required, MaxLength(50)]
        public string Module { get; set; } = default!;

        [Required, MaxLength(150)]
        public string NameEn { get; set; } = default!;

        [MaxLength(150)]
        public string? NameAr { get; set; }

        public ICollection<RolePermission> Roles { get; set; } = new List<RolePermission>();

        public ICollection<CashierPermissionOverride> Overrides { get; set; } = new List<CashierPermissionOverride>();
    }
}
