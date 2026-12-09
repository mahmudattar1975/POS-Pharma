using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Branch courier/driver (dbo.couriers). Kind is per courier ('employee' | 'external'),
    // not a global switch, so a branch can mix staff and external drivers.
    [Table("couriers")]
    public class Courier
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(100)]
        public string CompanyId { get; set; } = default!;

        [Required, MaxLength(100)]
        public string BranchId { get; set; } = default!;

        public Branch? Branch { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = default!;

        [Required, MaxLength(50)]
        public string Phone { get; set; } = default!;

        // 'employee' | 'external'
        [Required, MaxLength(20)]
        public string Kind { get; set; } = default!;

        [MaxLength(100)]
        public string? Vehicle { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public ICollection<DeliveryOrder> Orders { get; set; } = new List<DeliveryOrder>();
    }
}
