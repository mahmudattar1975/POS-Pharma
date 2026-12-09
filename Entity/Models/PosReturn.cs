using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    public enum PosReturnRefundMethod
    {
        Unknown = 0,
        Cash = 1,
        Other = 2, // preserves existing numeric value; non-cash method not further classified
        Card = 3,
        Insurance = 4,
        Points = 5,
        Wasfaty = 6,
        StoreCredit = 7,
        OriginalTender = 8,
    }

    [Table("pos_return")]
    public class PosReturn
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(OriginalPos))]
        public int OriginalPosId { get; set; }
        public Pos? OriginalPos { get; set; }

        [ForeignKey(nameof(Cashier))]
        public int CashierId { get; set; }
        public Cashier? Cashier { get; set; }

        [ForeignKey(nameof(Shift))]
        public int ShiftId { get; set; }
        public Shift? Shift { get; set; }

        public DateTime ReturnDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalRefund { get; set; }

        // How the customer was refunded. Per-method output is separate from drawer source.
        // Card / Insurance / Points / Wasfaty / StoreCredit / OriginalTender / Other are tracked
        // separately for per-method returned reconciliation. Unknown preserves legacy rows.
        public PosReturnRefundMethod RefundMethod { get; set; } = PosReturnRefundMethod.Cash;

        // Whether THIS return's money was paid out of the cash drawer. This - not RefundMethod -
        // controls which returns reduce shift ExpectedCash. False means another source was used.
        public bool PaidFromDrawer { get; set; } = true;

        [MaxLength(300)]
        public string? Reason { get; set; }

        public ICollection<PosReturnItem> Items { get; set; } = new List<PosReturnItem>();
    }
}
