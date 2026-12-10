using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Role <-> permission grant (composite PK). Role deletes cascade their grants;
    // permission rows are catalogue data and are never deleted while grants reference them.
    [Table("role_permissions")]
    public class RolePermission
    {
        public int RoleId { get; set; }

        [ForeignKey(nameof(RoleId))]
        public Role? Role { get; set; }

        [Required, MaxLength(80)]
        public string PermissionCode { get; set; } = default!;

        [ForeignKey(nameof(PermissionCode))]
        public Permission? Permission { get; set; }
    }
}
