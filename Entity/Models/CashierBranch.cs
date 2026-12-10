using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Branches a user is allowed to work in (composite PK in AppDbContext). Login at a
    // terminal whose branch is not assigned here is refused (enforced with token v2).
    [Table("cashier_branches")]
    public class CashierBranch
    {
        public int CashierId { get; set; }

        [ForeignKey(nameof(CashierId))]
        public Cashier? Cashier { get; set; }

        [Required, MaxLength(100)]
        public string CompanyId { get; set; } = default!;

        [Required, MaxLength(100)]
        public string BranchId { get; set; } = default!;

        public Branch? Branch { get; set; }
    }
}
