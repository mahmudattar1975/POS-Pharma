using PharmaApp.Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace PharmaApp.DataBase
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Pos> Pos { get; set; }
        public DbSet<PosItem> PosItems { get; set; }
        public DbSet<Cashier> Cashiers { get; set; }
        public DbSet<CommissionItem> CommissionItems { get; set; }
        public DbSet<PosReturn> PosReturns { get; set; }
        public DbSet<PosReturnItem> PosReturnItems { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<PosPayment> PosPayments { get; set; }
        public DbSet<CustVendor> CustVendors { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<ManufacturerLegacyCode> ManufacturerLegacyCodes { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleLine> SaleLines { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ReturnRecord> ReturnRecords { get; set; }
        public DbSet<ReturnLine> ReturnLines { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<ItemBarcode> ItemBarcodes { get; set; }
        public DbSet<CatalogueVersion> CatalogueVersions { get; set; }
        public DbSet<ItemCategory> ItemCategories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<UnitLegacyCode> UnitLegacyCodes { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Batch> Batches { get; set; }
        public DbSet<ReceivingBackupEvent> ReceivingBackupEvents { get; set; }
        public DbSet<Offer> Offers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Financial/audit records must never silently cascade-delete - e.g. deleting a
            // Cashier should not wipe out their entire sales history, and it also happens to be
            // what SQL Server requires here anyway (multiple cascade paths reach Cashier/Pos
            // through pos_return + pos_return_item, which it refuses to create by default).
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // Barcode is the only item key now that dbo.item is gone; index it for the
            // commission lookup and per-item reporting queries.
            modelBuilder.Entity<PosItem>().HasIndex(i => i.Barcode);
            modelBuilder.Entity<CommissionItem>().HasIndex(c => c.Barcode);

            // Stable text keys shared with the React app's Prisma models (unique there too).
            modelBuilder.Entity<CustVendor>().HasIndex(v => v.VendorNo).IsUnique();
            modelBuilder.Entity<Manufacturer>().HasIndex(m => m.CompanyNo).IsUnique();
            modelBuilder.Entity<ManufacturerLegacyCode>().HasIndex(c => c.LegacyCode).IsUnique();

            // Pharmacy-App-owned mirror tables (dbo.sales/items/batches/...). Relationships
            // and indexes below match the live database (Prisma-owned names and delete
            // actions) so scaffolding stays a no-op there; the baseline migration is guarded
            // exactly like AddCustVendorManufacturers. Batches/Offers/ItemBarcodes have no
            // FKs in the live database, so they deliberately get no navigation here.
            modelBuilder.Entity<Sale>().HasIndex(s => s.InvoiceNo).IsUnique().HasDatabaseName("sales_invoiceNo_key");
            modelBuilder.Entity<Sale>().HasIndex(s => s.BranchId).HasDatabaseName("sales_branchId_idx");
            modelBuilder.Entity<Sale>().HasIndex(s => new { s.CompanyId, s.BranchId }).HasDatabaseName("sales_companyId_branchId_idx");
            modelBuilder.Entity<SaleLine>().HasOne(l => l.Sale).WithMany(s => s.Lines).HasForeignKey(l => l.SaleId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Payment>().HasOne(p => p.Sale).WithMany(s => s.Payments).HasForeignKey(p => p.SaleId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ReturnRecord>().HasIndex(r => r.ReturnNo).IsUnique().HasDatabaseName("return_records_returnNo_key");
            modelBuilder.Entity<ReturnRecord>().HasIndex(r => r.BranchId).HasDatabaseName("return_records_branchId_idx");
            modelBuilder.Entity<ReturnRecord>().HasIndex(r => new { r.CompanyId, r.BranchId }).HasDatabaseName("return_records_companyId_branchId_idx");
            modelBuilder.Entity<ReturnRecord>().HasOne(r => r.Sale).WithMany(s => s.Returns).HasForeignKey(r => r.OriginalInvoiceId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ReturnLine>().HasOne(l => l.ReturnRecord).WithMany(r => r.Lines).HasForeignKey(l => l.ReturnRecordId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Branch>().HasIndex(b => b.Code).IsUnique().HasDatabaseName("branches_code_key");
            modelBuilder.Entity<Branch>().HasIndex(b => b.IsActive).HasDatabaseName("branches_isActive_idx");
            modelBuilder.Entity<Branch>().HasIndex(b => b.CompanyId).HasDatabaseName("branches_companyId_idx");

            modelBuilder.Entity<Item>().HasOne(i => i.CategoryMaster).WithMany(c => c.ItemsMain).HasForeignKey(i => i.CategoryId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Item>().HasOne(i => i.SubCategoryMaster).WithMany(c => c.ItemsSub).HasForeignKey(i => i.SubCategoryId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Item>().HasOne(i => i.Brand).WithMany().HasForeignKey(i => i.BrandId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Item>().HasOne(i => i.UnitMaster).WithMany().HasForeignKey(i => i.UnitId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Item>().HasOne(i => i.Manufacturer).WithMany().HasForeignKey(i => i.ManufacturerId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Item>().HasOne(i => i.Vendor).WithMany().HasForeignKey(i => i.VendorId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Item>().HasIndex(i => i.LegacyId).IsUnique().HasDatabaseName("items_legacyId_key");
            modelBuilder.Entity<Item>().HasIndex(i => i.ItemCode).IsUnique().HasDatabaseName("items_itemCode_key");
            modelBuilder.Entity<Item>().HasIndex(i => i.Barcode).HasDatabaseName("items_barcode_idx");
            modelBuilder.Entity<Item>().HasIndex(i => i.Barcode).IsUnique().HasDatabaseName("items_barcode_noncosmetic_key");
            modelBuilder.Entity<Item>().HasIndex(i => i.ItemNo).HasDatabaseName("items_itemNo_idx");
            modelBuilder.Entity<Item>().HasIndex(i => i.Gtin).HasDatabaseName("items_gtin_idx");
            modelBuilder.Entity<Item>().HasIndex(i => i.BrandId).HasDatabaseName("items_brandId_idx");
            modelBuilder.Entity<Item>().HasIndex(i => i.UnitId).HasDatabaseName("items_unitId_idx");
            modelBuilder.Entity<Item>().HasIndex(i => i.SubCategoryId).HasDatabaseName("items_subCategoryId_idx");
            modelBuilder.Entity<Item>().HasIndex(i => i.ManufacturerId).HasDatabaseName("items_manufacturerId_idx");
            modelBuilder.Entity<Item>().HasIndex(i => i.ManufacturerNo).HasDatabaseName("items_manufacturerNo_idx");
            modelBuilder.Entity<Item>().HasIndex(i => i.VendorId).HasDatabaseName("items_vendorId_idx");
            modelBuilder.Entity<Item>().HasIndex(i => i.VendorNo).HasDatabaseName("items_vendorNo_idx");
            modelBuilder.Entity<Item>().HasIndex(i => i.CategoryId).HasDatabaseName("items_categoryId_idx");
            modelBuilder.Entity<Item>().HasIndex(i => i.AtcCode).HasDatabaseName("items_atcCode_idx");
            modelBuilder.Entity<Item>().HasIndex(i => i.SfdaRegistrationNo).HasDatabaseName("items_sfdaRegistrationNo_idx");
            modelBuilder.Entity<Item>().HasIndex(i => i.IsActive).HasDatabaseName("items_isActive_idx");
            modelBuilder.Entity<Item>().HasIndex(i => new { i.NameEn, i.Id }).HasDatabaseName("IX_items_nameEn_id");
            // dbo.items.id/itemNo are DECIMAL(8,0). A Column(TypeName) sets the store type but not
            // EF's precision facet, and a decimal KEY without it raises a truncation warning.
            modelBuilder.Entity<Item>().Property(i => i.Id).HasPrecision(8, 0);
            modelBuilder.Entity<Item>().Property(i => i.ItemNo).HasPrecision(8, 0);

            modelBuilder.Entity<ItemBarcode>().HasIndex(b => b.Barcode).IsUnique().HasDatabaseName("ItemBarcodes_Barcode_key");
            modelBuilder.Entity<ItemBarcode>().HasIndex(b => b.ItemId).HasDatabaseName("ItemBarcodes_ItemId_idx");

            modelBuilder.Entity<ItemCategory>().HasOne(c => c.Parent).WithMany(c => c.Children).HasForeignKey(c => c.ParentCategoryID).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ItemCategory>().HasIndex(c => c.CategoryCode).IsUnique().HasDatabaseName("Categories_CategoryCode_key");

            modelBuilder.Entity<Brand>().HasOne(b => b.Manufacturer).WithMany().HasForeignKey(b => b.ManufacturerID).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Brand>().HasIndex(b => b.BrandCode).IsUnique().HasDatabaseName("BrandMaster_BrandCode_key");
            modelBuilder.Entity<Brand>().HasIndex(b => b.ManufacturerID).HasDatabaseName("BrandMaster_ManufacturerID_idx");

            modelBuilder.Entity<Unit>().HasIndex(u => u.UnitCode).IsUnique().HasDatabaseName("Units_UnitCode_key");
            modelBuilder.Entity<UnitLegacyCode>().HasOne(u => u.Unit).WithMany(u => u.LegacyCodes).HasForeignKey(u => u.UnitID).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<UnitLegacyCode>().HasIndex(u => u.LegacyCode).IsUnique().HasDatabaseName("UnitLegacyCodes_LegacyCode_key");
            modelBuilder.Entity<UnitLegacyCode>().HasIndex(u => u.UnitID).HasDatabaseName("UnitLegacyCodes_UnitID_idx");

            modelBuilder.Entity<Location>().HasIndex(l => l.LocationCode).IsUnique().HasDatabaseName("Locations_LocationCode_key");
            modelBuilder.Entity<Location>().HasIndex(l => l.IsActive).HasDatabaseName("Locations_IsActive_idx");

            modelBuilder.Entity<Batch>().HasIndex(b => new { b.BranchId, b.ItemId, b.BatchNo }).HasDatabaseName("batches_branchId_itemId_batchNo_idx");
            modelBuilder.Entity<Batch>().HasIndex(b => new { b.CompanyId, b.BranchId, b.ItemId, b.BatchNo }).HasDatabaseName("batches_companyId_branchId_itemId_batchNo_idx");
            modelBuilder.Entity<ReceivingBackupEvent>().HasIndex(e => new { e.BranchId, e.ItemId, e.BatchNo }).HasDatabaseName("receiving_backup_events_branch_item_batch_idx");
            modelBuilder.Entity<ReceivingBackupEvent>().HasIndex(e => new { e.CompanyId, e.BranchId, e.ItemId, e.BatchNo }).HasDatabaseName("receiving_backup_events_companyId_branchId_itemId_batchNo_idx");
        }
    }
}
