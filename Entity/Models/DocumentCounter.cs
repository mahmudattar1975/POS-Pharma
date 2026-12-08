using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma DocumentCounter model (dbo.document_counters):
    // per-tenant/branch document-number sequences (sale/purchase/return kinds). Unlike
    // the sales mirror, this table has no live rows yet - numbering is still allocated
    // by the browser store. Composite key (CompanyId, BranchId, DocKind) is configured
    // fluently in AppDbContext.
    [Table("document_counters")]
    public class DocumentCounter
    {
        [Required, MaxLength(100)]
        public string CompanyId { get; set; } = default!;

        [Required, MaxLength(100)]
        public string BranchId { get; set; } = default!;

        // 'sale_simplified' | 'sale_standard' | 'sale_return' | 'purchase' | 'purchase_return'
        [Required, MaxLength(50)]
        public string DocKind { get; set; } = default!;

        public int NextValue { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
