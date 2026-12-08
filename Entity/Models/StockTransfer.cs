using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma StockTransfer model (dbo.stock_transfers): the
    // inter-branch transfer ledger. A request is opened by the source branch and decided
    // by an administrator; approval moves batch stock atomically in the React server.
    // Both branch FKs are composite (companyId, branchId) -> branches(companyId, id),
    // configured fluently in AppDbContext.
    [Table("stock_transfers")]
    public class StockTransfer
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(50)]
        public string TransferNo { get; set; } = default!;

        [Required, MaxLength(100)]
        public string CompanyId { get; set; } = default!;

        [Required, MaxLength(100)]
        public string FromBranchId { get; set; } = default!;

        public Branch? FromBranch { get; set; }

        [Required, MaxLength(100)]
        public string ToBranchId { get; set; } = default!;

        public Branch? ToBranch { get; set; }

        // 'pending' | 'approved' | 'rejected' | 'cancelled'
        [Required, MaxLength(20)]
        public string Status { get; set; } = default!;

        [MaxLength(1000)]
        public string? Notes { get; set; }

        [MaxLength(100)]
        public string? RequestedBy { get; set; }

        public DateTime RequestedAt { get; set; }

        [MaxLength(100)]
        public string? DecidedBy { get; set; }

        public DateTime? DecidedAt { get; set; }

        [MaxLength(1000)]
        public string? DecisionNote { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public ICollection<StockTransferLine> Lines { get; set; } = new List<StockTransferLine>();
    }
}
