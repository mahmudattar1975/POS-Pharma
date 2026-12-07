using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Idempotency ledger for receiving/reversal backups (dbo.receiving_backup_events):
    // a replayed backup must never add stock twice.
    [Table("receiving_backup_events")]
    public class ReceivingBackupEvent
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(10)]
        public string Kind { get; set; } = default!;

        [Required, MaxLength(100)]
        public string BranchId { get; set; } = default!;

        [Required, MaxLength(100)]
        public string CompanyId { get; set; } = default!;

        [Column(TypeName = "decimal(8,0)")]
        public decimal ItemId { get; set; }

        [Required, MaxLength(50)]
        public string BatchNo { get; set; } = default!;

        public int Qty { get; set; }

        public int CashierId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
