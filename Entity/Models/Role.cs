using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Role master (dbo.roles), per company. System roles are seeded (ADMIN, PHARMACIST,
    // CASHIER, ...) with a fixed permission matrix; custom roles can be added from the
    // Settings > Users & Roles screen. Unique (CompanyId, Code).
    [Table("roles")]
    public class Role
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string CompanyId { get; set; } = default!;

        [Required, MaxLength(50)]
        public string Code { get; set; } = default!;

        [Required, MaxLength(100)]
        public string NameEn { get; set; } = default!;

        [Required, MaxLength(100)]
        public string NameAr { get; set; } = default!;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsSystem { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public ICollection<RolePermission> Permissions { get; set; } = new List<RolePermission>();

        public ICollection<CashierRole> Users { get; set; } = new List<CashierRole>();
    }
}
