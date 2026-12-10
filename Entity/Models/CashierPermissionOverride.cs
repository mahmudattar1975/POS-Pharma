using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Direct per-user permission exception (composite PK in AppDbContext):
    // IsAllow = true grants on top of roles, false denies despite role grants.
    // Effective permission = (role grants union allows) minus denies.
    [Table("cashier_permission_overrides")]
    public class CashierPermissionOverride
    {
        public int CashierId { get; set; }

        [ForeignKey(nameof(CashierId))]
        public Cashier? Cashier { get; set; }

        [Required, MaxLength(80)]
        public string PermissionCode { get; set; } = default!;

        [ForeignKey(nameof(PermissionCode))]
        public Permission? Permission { get; set; }

        public bool IsAllow { get; set; }
    }
}
