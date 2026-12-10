using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    [Table("cashier")]
    public class Cashier
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Username { get; set; } = default!;

        [Required]
        public string PasswordHash { get; set; } = default!;

        [Required, MaxLength(100)]
        public string FullName { get; set; } = default!;

        public bool IsActive { get; set; } = true;

        // Gates CashierController (creating other accounts) and CommissionItemController
        // (editing the commission list) - a regular cashier must not be able to grant themselves
        // commission or create new logins.
        public bool IsAdmin { get; set; } = false;

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        // RBAC Phase 1 extensions (see Pharmacy-App .mdfile/users-permissions-design.md):
        // contact details, home branch, lockout state and the permission-version counter
        // bumped on every role/permission change so stale JWTs lose effect immediately.
        [MaxLength(150)]
        public string? Email { get; set; }

        [MaxLength(30)]
        public string? Phone { get; set; }

        [MaxLength(100)]
        public string? DefaultBranchId { get; set; }

        public bool MustChangePassword { get; set; }

        public int FailedLoginCount { get; set; }

        public DateTime? LockedUntil { get; set; }

        public DateTime? LastLoginAt { get; set; }

        public int PermissionVersion { get; set; } = 1;

        public ICollection<CashierRole> Roles { get; set; } = new List<CashierRole>();

        public ICollection<CashierBranch> Branches { get; set; } = new List<CashierBranch>();

        public ICollection<CashierPermissionOverride> PermissionOverrides { get; set; } = new List<CashierPermissionOverride>();
    }
}
