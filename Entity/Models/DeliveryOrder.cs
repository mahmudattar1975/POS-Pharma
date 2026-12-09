using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma DeliveryOrder model (dbo.delivery_orders): a customer
    // delivery order at one branch. Deliberately not a sale - it can be rejected/cancelled
    // before any invoice exists; SaleId links the POS invoice created at dispatch.
    // Totals are a creation-time snapshot (fee computed from delivery_settings then).
    [Table("delivery_orders")]
    public class DeliveryOrder
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(50)]
        public string OrderNo { get; set; } = default!;

        [Required, MaxLength(100)]
        public string CompanyId { get; set; } = default!;

        [Required, MaxLength(100)]
        public string BranchId { get; set; } = default!;

        public Branch? Branch { get; set; }

        // 'phone' | 'whatsapp' | 'web' | 'branch' | 'platform'
        [Required, MaxLength(20)]
        public string Source { get; set; } = default!;

        [MaxLength(100)]
        public string? PlatformName { get; set; }

        [MaxLength(100)]
        public string? PlatformOrderNo { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal? PlatformCommission { get; set; }

        [Required, MaxLength(100)]
        public string CustomerName { get; set; } = default!;

        [Required, MaxLength(50)]
        public string CustomerPhone { get; set; } = default!;

        [MaxLength(500)]
        public string? CustomerAddress { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        // 'new' | 'preparing' | 'ready' | 'out_for_delivery' | 'delivered' | 'cancelled' | 'rejected'
        [Required, MaxLength(30)]
        public string Status { get; set; } = default!;

        // 'cod' | 'prepaid'
        [Required, MaxLength(20)]
        public string PaymentMode { get; set; } = default!;

        // 'unpaid' | 'paid' | 'refunded'
        [Required, MaxLength(20)]
        public string PaymentStatus { get; set; } = default!;

        [Column(TypeName = "decimal(10,3)")]
        public decimal? DistanceKm { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal SubtotalExclVat { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal VatAmount { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal DeliveryFee { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalInclVat { get; set; }

        [MaxLength(100)]
        public string? CourierId { get; set; }

        public Courier? Courier { get; set; }

        [MaxLength(100)]
        public string? SaleId { get; set; }

        [MaxLength(100)]
        public string? WasfatyRefNo { get; set; }

        [MaxLength(100)]
        public string? RequestedBy { get; set; }

        public DateTime RequestedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public ICollection<DeliveryOrderLine> Lines { get; set; } = new List<DeliveryOrderLine>();
    }
}
