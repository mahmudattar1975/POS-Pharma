using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaApp.Entity.Models
{
    // Mirror of Pharmacy-App's Prisma Item model (dbo.items) - the single item master
    // since dbo.item was dropped. The React app owns this table and its writes (import
    // writer allocates the numeric row-number id); this entity exists so the dotnet-pos
    // EF model covers the whole shared database. Column set follows the live table,
    // including the legacy LocationCode/RegistratioNo NOT NULL placeholders.
    [Table("items")]
    public class Item
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None), Column(TypeName = "decimal(8,0)")]
        public decimal Id { get; set; }

        [MaxLength(100)]
        public string? LegacyId { get; set; }

        [Column(TypeName = "decimal(8,0)")]
        public decimal? ItemNo { get; set; }

        [MaxLength(50)]
        public string? ItemCode { get; set; }

        [Required, MaxLength(50)]
        public string Barcode { get; set; } = default!;

        public bool IsCosmeticBarcode { get; set; }

        [MaxLength(32)]
        public string? Gtin { get; set; }

        [Required, MaxLength(100)]
        public string NameAr { get; set; } = default!;

        [Required, MaxLength(100)]
        public string NameEn { get; set; } = default!;

        [MaxLength(100)]
        public string? GenericName { get; set; }

        [MaxLength(100)]
        public string? ActiveIngredient { get; set; }

        [MaxLength(50)]
        public string? Strength { get; set; }

        [MaxLength(100)]
        public string? DosageForm { get; set; }

        [MaxLength(100)]
        public string? RouteOfAdministration { get; set; }

        public int? CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public ItemCategory? CategoryMaster { get; set; }

        public int? SubCategoryId { get; set; }

        [ForeignKey(nameof(SubCategoryId))]
        public ItemCategory? SubCategoryMaster { get; set; }

        [Required, MaxLength(100)]
        public string Category { get; set; } = default!;

        public int? BrandId { get; set; }

        [ForeignKey(nameof(BrandId))]
        public Brand? Brand { get; set; }

        [MaxLength(50)]
        public string? ItemType { get; set; }

        public int? ManufacturerId { get; set; }

        [ForeignKey(nameof(ManufacturerId))]
        public Manufacturer? Manufacturer { get; set; }

        [MaxLength(50)]
        public string? ManufacturerNo { get; set; }

        public int? VendorId { get; set; }

        [ForeignKey(nameof(VendorId))]
        public CustVendor? Vendor { get; set; }

        [MaxLength(50)]
        public string? VendorNo { get; set; }

        public int? UnitId { get; set; }

        [ForeignKey(nameof(UnitId))]
        public Unit? UnitMaster { get; set; }

        [Required, MaxLength(100)]
        public string Unit { get; set; } = default!;

        public int? PackSize { get; set; }

        [MaxLength(100)]
        public string? ControlledStatus { get; set; }

        [MaxLength(100)]
        public string? DrugClass { get; set; }

        [MaxLength(50)]
        public string? AtcCode { get; set; }

        [MaxLength(50)]
        public string? SfdaRegistrationNo { get; set; }

        [MaxLength(100)]
        public string? CountryOfOrigin { get; set; }

        [MaxLength(100)]
        public string? StorageCondition { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal BasePrice { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal? CostPrice { get; set; }

        [Column(TypeName = "decimal(6,4)")]
        public decimal VatRate { get; set; }

        public int ReorderLevel { get; set; }

        public int? MinimumStock { get; set; }

        public int? MaximumStock { get; set; }

        [Required, MaxLength(50)]
        public string LocationCode { get; set; } = " ";

        [Required, MaxLength(50)]
        public string RegistratioNo { get; set; } = " ";

        public bool IsActive { get; set; } = true;

        public bool RequiresBatchTracking { get; set; }

        public bool RequiresExpiryDate { get; set; } = true;

        public bool RequiresSerialNumber { get; set; }

        public bool RequiresPrescription { get; set; }

        public bool IsControlledDrug { get; set; }

        public bool IsNarcotic { get; set; }

        public bool IsTaxable { get; set; } = true;

        public bool IsTemperatureSensitive { get; set; }
    }
}
