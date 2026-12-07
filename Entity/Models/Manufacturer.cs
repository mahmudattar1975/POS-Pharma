using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Manufacturer / company master shared with the React app (its Prisma Manufacturer
    // model maps the same dbo.Manufacturers table). CompanyNo is the stable MN001-style
    // text key stored on items (Item.manufacturerNo); old numeric CompanyNo values remain
    // resolvable through ManufacturerLegacyCodes. The table predates this EF model (created
    // by the React server's Prisma migrations) - the migration that adds this entity is
    // guarded so it is a no-op where the table already exists.
    [Table("Manufacturers")]
    public class Manufacturer
    {
        [Key]
        public int ManufacturerID { get; set; }

        [Required, MaxLength(50)]
        public string CompanyNo { get; set; } = default!;

        [Required, MaxLength(150)]
        public string ManufacturerNameAr { get; set; } = default!;

        [Required, MaxLength(150)]
        public string ManufacturerNameEn { get; set; } = default!;

        [MaxLength(2000)]
        public string? Details { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime? UpdatedAt { get; set; }

        public ICollection<ManufacturerLegacyCode> LegacyCodes { get; set; } = new List<ManufacturerLegacyCode>();
    }
}
