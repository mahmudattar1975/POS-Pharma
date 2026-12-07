using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Shared branch master (dbo.branches), owned by the React app's Prisma models and
    // edited from its Settings > Branches screen. A terminal's own branch is selected by
    // its app-server branch.json, never by this table alone.
    [Table("branches")]
    public class Branch
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), MaxLength(100)]
        public string Id { get; set; } = default!;

        [Required, MaxLength(100)]
        public string CompanyId { get; set; } = default!;

        [Required, MaxLength(50)]
        public string Code { get; set; } = default!;

        [Required, MaxLength(100)]
        public string NameEn { get; set; } = default!;

        [Required, MaxLength(100)]
        public string NameAr { get; set; } = default!;

        [MaxLength(100)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? Phone { get; set; }

        [MaxLength(100)]
        public string? VatNumber { get; set; }

        [MaxLength(100)]
        public string? CrNumber { get; set; }

        [MaxLength(50)]
        public string? GlnNo { get; set; }

        [MaxLength(100)]
        public string? CostCenterId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
    }
}
