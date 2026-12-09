using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Per-branch delivery configuration (dbo.delivery_settings), owned by the React app.
    // Business-editable from its Settings screen: fee mode/amounts, courier-kind default and
    // payment modes. Composite key (CompanyId, BranchId) and the composite branch FK are
    // configured fluently in AppDbContext.
    [Table("delivery_settings")]
    public class DeliverySetting
    {
        [Required, MaxLength(100)]
        public string CompanyId { get; set; } = default!;

        [Required, MaxLength(100)]
        public string BranchId { get; set; } = default!;

        public Branch? Branch { get; set; }

        public bool Enabled { get; set; }

        // 'employee' | 'external'
        [Required, MaxLength(20)]
        public string DefaultCourierKind { get; set; } = default!;

        // 'flat' | 'per_km'
        [Required, MaxLength(20)]
        public string FeeMode { get; set; } = default!;

        [Column(TypeName = "decimal(12,3)")]
        public decimal BaseFee { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal PerKmRate { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal? MaxFee { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal? FreeAboveAmount { get; set; }

        public bool CodEnabled { get; set; } = true;

        public bool PrepaidEnabled { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
