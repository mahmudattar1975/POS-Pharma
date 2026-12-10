using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // User <-> role assignment (composite PK in AppDbContext). A user may hold several
    // roles; effective permissions are the union of role grants plus direct overrides.
    [Table("cashier_roles")]
    public class CashierRole
    {
        public int CashierId { get; set; }

        [ForeignKey(nameof(CashierId))]
        public Cashier? Cashier { get; set; }

        public int RoleId { get; set; }

        [ForeignKey(nameof(RoleId))]
        public Role? Role { get; set; }
    }
}
