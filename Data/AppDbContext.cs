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
        public DbSet<ShiftCashMovement> ShiftCashMovements { get; set; }
        public DbSet<CashSession> CashSessions { get; set; }
        public DbSet<ShiftClosingPayment> ShiftClosingPayments { get; set; }
        public DbSet<ShiftCashCountDetail> ShiftCashCountDetails { get; set; }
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
        public DbSet<DocumentCounter> DocumentCounters { get; set; }
        public DbSet<PurchaseInvoiceMirror> PurchaseInvoiceMirrors { get; set; }
        public DbSet<PurchaseLineMirror> PurchaseLineMirrors { get; set; }
        public DbSet<StockTransfer> StockTransfers { get; set; }
        public DbSet<StockTransferLine> StockTransferLines { get; set; }
        public DbSet<DeliverySetting> DeliverySettings { get; set; }
        public DbSet<Courier> Couriers { get; set; }
        public DbSet<DeliveryOrder> DeliveryOrders { get; set; }
        public DbSet<DeliveryOrderLine> DeliveryOrderLines { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<CashierRole> CashierRoles { get; set; }
        public DbSet<CashierBranch> CashierBranches { get; set; }
        public DbSet<CashierPermissionOverride> CashierPermissionOverrides { get; set; }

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

            // Shift close/reconciliation reads: every shift lookup filters CashierId + Status
            // (Current/Open/Close) or CashierId + OpenedAt (History); close sums filter
            // Pos.ShiftId+Status, PosPayment legs by PosId+Method, returns by ShiftId.
            // Legacy rows take the Model A defaults (enums start at 1; CLR default 0 is undefined).
            modelBuilder.Entity<Shift>().Property(s => s.ShiftType).HasDefaultValue(ShiftType.Individual);
            modelBuilder.Entity<Shift>().Property(s => s.CashOwnershipModel).HasDefaultValue(CashOwnershipModel.IndividualCashier);
            modelBuilder.Entity<Shift>().HasIndex(s => new { s.CashierId, s.Status }).HasDatabaseName("IX_shift_cashier_status");
            modelBuilder.Entity<Shift>().HasIndex(s => new { s.CashierId, s.OpenedAt }).HasDatabaseName("IX_shift_cashier_openedAt");
            modelBuilder.Entity<Shift>()
                .HasOne<Cashier>().WithMany()
                .HasForeignKey(s => s.ClosedByCashierId)
                .HasConstraintName("FK_shift_closedByCashier")
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ShiftCashMovement>().HasIndex(m => new { m.ShiftId, m.CreatedAt }).HasDatabaseName("IX_shift_cash_movement_shift_created");
            modelBuilder.Entity<ShiftCashMovement>().HasIndex(m => new { m.ShiftId, m.Kind }).HasDatabaseName("IX_shift_cash_movement_shift_kind");
            // Shared-terminal sessions: at most one OPEN session per cashier (filtered unique),
            // plus shift-scoped lookups for guards/summaries. Closing snapshots are keyed by shift.
            modelBuilder.Entity<CashSession>()
                .HasIndex(s => s.CashierId)
                .IsUnique()
                .HasFilter("[Status] = 1")
                .HasDatabaseName("UX_cash_session_cashier_open");
            modelBuilder.Entity<CashSession>().HasIndex(s => new { s.ShiftId, s.Status }).HasDatabaseName("IX_cash_session_shift_status");
            modelBuilder.Entity<ShiftClosingPayment>().HasIndex(p => new { p.ShiftId, p.Method }).IsUnique().HasDatabaseName("UX_shift_closing_payment_shift_method");
            modelBuilder.Entity<ShiftCashCountDetail>().HasIndex(d => d.ShiftId).HasDatabaseName("IX_shift_cash_count_detail_shift");
            modelBuilder.Entity<ShiftCashCountDetail>().HasIndex(d => new { d.ShiftId, d.CountKind }).HasDatabaseName("IX_shift_cash_count_detail_shift_kind");
            modelBuilder.Entity<ShiftCashCountDetail>().Property(d => d.CountKind).HasDefaultValue(ShiftCashCountKind.Close);
            // At most one OPEN shared shift per terminal code - the DB-level backstop behind
            // ShiftController.Open's check, closing the concurrent-open race. Individual rows
            // have a null code and are excluded by the filter.
            modelBuilder.Entity<Shift>()
                .HasIndex(s => s.TerminalCode)
                .IsUnique()
                .HasFilter("[ShiftType] = 2 AND [Status] = 1 AND [TerminalCode] IS NOT NULL")
                .HasDatabaseName("UX_shift_terminal_open");
            modelBuilder.Entity<Pos>().HasIndex(p => new { p.ShiftId, p.Status }).HasDatabaseName("IX_pos_shift_status");
            modelBuilder.Entity<PosPayment>().HasIndex(p => new { p.PosId, p.Method }).HasDatabaseName("IX_pos_payment_pos_method");

            // Barcode is the only item key now that dbo.item is gone; index it for the
            // commission lookup and per-item reporting queries.
            modelBuilder.Entity<PosItem>().HasIndex(i => i.Barcode);
            modelBuilder.Entity<CommissionItem>().HasIndex(c => c.Barcode);

            // Optional checkout retry key. Filtered uniqueness preserves legacy rows and permits
            // any number of callers that omit the key, while making concurrent retries safe.
            modelBuilder.Entity<Pos>()
                .HasIndex(p => p.IdempotencyKey)
                .IsUnique()
                .HasFilter("[IdempotencyKey] IS NOT NULL")
                .HasDatabaseName("IX_pos_IdempotencyKey");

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

            // Purchasing mirror (dbo.purchase_invoices/purchase_lines + document_counters).
            // The branch FK is composite (companyId, branchId) -> branches(companyId, id),
            // backed by UX_branches_companyId_id; lines cascade from their invoice.
            modelBuilder.Entity<DocumentCounter>().HasKey(c => new { c.CompanyId, c.BranchId, c.DocKind });
            modelBuilder.Entity<Branch>().HasIndex(b => new { b.CompanyId, b.Id }).IsUnique().HasDatabaseName("UX_branches_companyId_id");
            modelBuilder.Entity<PurchaseInvoiceMirror>()
                .HasOne(p => p.Branch).WithMany()
                .HasForeignKey(p => new { p.CompanyId, p.BranchId })
                .HasPrincipalKey(b => new { b.CompanyId, b.Id })
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PurchaseInvoiceMirror>().HasIndex(p => p.InvoiceNo).IsUnique().HasDatabaseName("purchase_invoices_invoiceNo_key");
            modelBuilder.Entity<PurchaseInvoiceMirror>().HasIndex(p => new { p.CompanyId, p.BranchId, p.Date }).HasDatabaseName("purchase_invoices_companyId_branchId_date_idx");
            modelBuilder.Entity<PurchaseInvoiceMirror>().HasIndex(p => p.CompanyId).HasDatabaseName("purchase_invoices_companyId_idx");
            modelBuilder.Entity<PurchaseInvoiceMirror>().HasIndex(p => p.VendorInvoiceNo).HasDatabaseName("purchase_invoices_vendorInvoiceNo_idx");
            modelBuilder.Entity<PurchaseLineMirror>().HasOne(l => l.PurchaseInvoice).WithMany(p => p.Lines).HasForeignKey(l => l.PurchaseInvoiceId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<PurchaseLineMirror>().Property(l => l.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<PurchaseLineMirror>().HasIndex(l => l.ItemId).HasDatabaseName("purchase_lines_itemId_idx");
            modelBuilder.Entity<PurchaseLineMirror>().HasIndex(l => l.PurchaseInvoiceId).HasDatabaseName("purchase_lines_purchaseInvoiceId_idx");

            // Stock-transfer ledger (dbo.stock_transfers/stock_transfer_lines), owned by the
            // React app server. Both branch FKs are composite (companyId, branchId) ->
            // branches(companyId, id) via UX_branches_companyId_id; lines cascade.
            modelBuilder.Entity<StockTransfer>()
                .HasOne(t => t.FromBranch).WithMany()
                .HasForeignKey(t => new { t.CompanyId, t.FromBranchId })
                .HasPrincipalKey(b => new { b.CompanyId, b.Id })
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<StockTransfer>()
                .HasOne(t => t.ToBranch).WithMany()
                .HasForeignKey(t => new { t.CompanyId, t.ToBranchId })
                .HasPrincipalKey(b => new { b.CompanyId, b.Id })
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<StockTransfer>().HasIndex(t => t.TransferNo).IsUnique().HasDatabaseName("stock_transfers_transferNo_key");
            modelBuilder.Entity<StockTransfer>().HasIndex(t => new { t.CompanyId, t.Status, t.RequestedAt }).HasDatabaseName("stock_transfers_companyId_status_requestedAt_idx");
            modelBuilder.Entity<StockTransfer>().HasIndex(t => new { t.CompanyId, t.FromBranchId, t.Status }).HasDatabaseName("stock_transfers_companyId_fromBranchId_status_idx");
            modelBuilder.Entity<StockTransfer>().HasIndex(t => new { t.CompanyId, t.ToBranchId, t.Status }).HasDatabaseName("stock_transfers_companyId_toBranchId_status_idx");
            modelBuilder.Entity<StockTransferLine>().HasOne(l => l.Transfer).WithMany(t => t.Lines).HasForeignKey(l => l.TransferId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<StockTransferLine>().HasIndex(l => new { l.TransferId, l.LineNo }).IsUnique().HasDatabaseName("stock_transfer_lines_transferId_lineNo_key");
            modelBuilder.Entity<StockTransferLine>().HasIndex(l => l.TransferId).HasDatabaseName("stock_transfer_lines_transferId_idx");

            // Delivery ledger (dbo.delivery_settings/couriers/delivery_orders/delivery_order_lines),
            // owned by the React app server. Branch FKs are composite (companyId, branchId) ->
            // branches(companyId, id); the courier FK is composite via UX_couriers_company_branch_id.
            modelBuilder.Entity<DeliverySetting>().HasKey(s => new { s.CompanyId, s.BranchId });
            modelBuilder.Entity<DeliverySetting>()
                .HasOne(s => s.Branch).WithMany()
                .HasForeignKey(s => new { s.CompanyId, s.BranchId })
                .HasPrincipalKey(b => new { b.CompanyId, b.Id })
                .HasConstraintName("FK_delivery_settings_branch_company")
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Courier>().HasIndex(c => new { c.CompanyId, c.BranchId, c.Id }).IsUnique().HasDatabaseName("UX_couriers_company_branch_id");
            modelBuilder.Entity<Courier>().HasIndex(c => new { c.CompanyId, c.BranchId }).HasDatabaseName("couriers_companyId_branchId_idx");
            modelBuilder.Entity<Courier>()
                .HasOne(c => c.Branch).WithMany()
                .HasForeignKey(c => new { c.CompanyId, c.BranchId })
                .HasPrincipalKey(b => new { b.CompanyId, b.Id })
                .HasConstraintName("FK_couriers_branch_company")
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<DeliveryOrder>()
                .HasOne(o => o.Branch).WithMany()
                .HasForeignKey(o => new { o.CompanyId, o.BranchId })
                .HasPrincipalKey(b => new { b.CompanyId, b.Id })
                .HasConstraintName("FK_delivery_orders_branch_company")
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<DeliveryOrder>()
                .HasOne(o => o.Courier).WithMany(c => c.Orders)
                .HasForeignKey(o => new { o.CompanyId, o.BranchId, o.CourierId })
                .HasPrincipalKey(c => new { c.CompanyId, c.BranchId, c.Id })
                .HasConstraintName("FK_delivery_orders_courier_company_branch")
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<DeliveryOrder>().HasIndex(o => o.OrderNo).IsUnique().HasDatabaseName("delivery_orders_orderNo_key");
            modelBuilder.Entity<DeliveryOrder>().HasIndex(o => new { o.CompanyId, o.BranchId, o.Status }).HasDatabaseName("delivery_orders_companyId_branchId_status_idx");
            modelBuilder.Entity<DeliveryOrder>().HasIndex(o => new { o.CompanyId, o.Status, o.RequestedAt }).HasDatabaseName("delivery_orders_companyId_status_requestedAt_idx");
            modelBuilder.Entity<DeliveryOrder>().HasIndex(o => new { o.BranchId, o.Status }).HasDatabaseName("delivery_orders_branchId_status_idx");
            modelBuilder.Entity<DeliveryOrderLine>().HasOne(l => l.Order).WithMany(o => o.Lines).HasForeignKey(l => l.OrderId).HasConstraintName("FK_delivery_order_lines_order").OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<DeliveryOrderLine>().Property(l => l.Id).HasDefaultValueSql("NEWID()");
            modelBuilder.Entity<DeliveryOrderLine>().HasIndex(l => new { l.OrderId, l.LineNo }).IsUnique().HasDatabaseName("delivery_order_lines_orderId_lineNo_key");
            modelBuilder.Entity<DeliveryOrderLine>().HasIndex(l => l.OrderId).HasDatabaseName("delivery_order_lines_orderId_idx");

            // RBAC (Phase 1): roles/permissions and the assignment joins. Constraint names
            // match the shared Prisma migration so guarded-baseline scaffolds stay no-ops.
            modelBuilder.Entity<Role>().HasIndex(r => new { r.CompanyId, r.Code }).IsUnique().HasDatabaseName("UX_roles_company_code");
            modelBuilder.Entity<RolePermission>().HasKey(p => new { p.RoleId, p.PermissionCode });
            modelBuilder.Entity<RolePermission>().HasOne(p => p.Role).WithMany(r => r.Permissions).HasForeignKey(p => p.RoleId).HasConstraintName("FK_role_permissions_role").OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<RolePermission>().HasOne(p => p.Permission).WithMany(p => p.Roles).HasForeignKey(p => p.PermissionCode).HasConstraintName("FK_role_permissions_permission").OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<CashierRole>().HasKey(c => new { c.CashierId, c.RoleId });
            modelBuilder.Entity<CashierRole>().HasOne(c => c.Cashier).WithMany(u => u.Roles).HasForeignKey(c => c.CashierId).HasConstraintName("FK_cashier_roles_cashier").OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<CashierRole>().HasOne(c => c.Role).WithMany(r => r.Users).HasForeignKey(c => c.RoleId).HasConstraintName("FK_cashier_roles_role").OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<CashierBranch>().HasKey(c => new { c.CashierId, c.BranchId });
            modelBuilder.Entity<CashierBranch>().HasOne(c => c.Cashier).WithMany(u => u.Branches).HasForeignKey(c => c.CashierId).HasConstraintName("FK_cashier_branches_cashier").OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<CashierBranch>()
                .HasOne(c => c.Branch).WithMany()
                .HasForeignKey(c => new { c.CompanyId, c.BranchId })
                .HasPrincipalKey(b => new { b.CompanyId, b.Id })
                .HasConstraintName("FK_cashier_branches_branch_company")
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<CashierPermissionOverride>().HasKey(c => new { c.CashierId, c.PermissionCode });
            modelBuilder.Entity<CashierPermissionOverride>().HasOne(c => c.Cashier).WithMany(u => u.PermissionOverrides).HasForeignKey(c => c.CashierId).HasConstraintName("FK_cashier_permission_overrides_cashier").OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<CashierPermissionOverride>().HasOne(c => c.Permission).WithMany(p => p.Overrides).HasForeignKey(c => c.PermissionCode).HasConstraintName("FK_cashier_permission_overrides_permission").OnDelete(DeleteBehavior.Restrict);

            // Audit columns on every table (shadow properties, so no entity file owns them):
            // CreatedBy/UpdatedBy NVARCHAR(100), stamped by AuditSaveChangesInterceptor.
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var builder = modelBuilder.Entity(entityType.ClrType);
                builder.Property<string>("CreatedBy").HasMaxLength(30);
                builder.Property<string>("UpdatedBy").HasMaxLength(30);
                builder.Property<int?>("CreatedById");
                builder.Property<int?>("UpdatedById");
            }
        }
    }
}
