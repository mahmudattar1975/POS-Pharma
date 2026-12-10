using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dotnetpos.Migrations
{
    /// <inheritdoc />
    public partial class AlterAuditUsername30 : Migration
    {
        // Shrink the CreatedBy/UpdatedBy username snapshots from NVARCHAR(100) to
        // NVARCHAR(30) on every business table (guarded; the shared Prisma migrations
        // 20261210150000/20261210160000 already applied this on the live database, so
        // this is a no-op there and recreates the lengths on a fresh one). Nullability
        // is preserved per column. Stampers truncate defensively to 30 chars.
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
SET ARITHABORT ON;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[batches] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[batches] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[branches] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[branches] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BrandMaster') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[BrandMaster] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BrandMaster') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[BrandMaster] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cash_session') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[cash_session] ALTER COLUMN [CreatedBy] NVARCHAR(30) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cash_session') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[cash_session] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[cashier] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[cashier] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CatalogueVersion') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[CatalogueVersion] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CatalogueVersion') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[CatalogueVersion] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Categories') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[Categories] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Categories') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[Categories] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.commission_item') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[commission_item] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.commission_item') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[commission_item] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.couriers') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[couriers] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.couriers') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[couriers] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CustVendor') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[CustVendor] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CustVendor') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[CustVendor] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[delivery_order_lines] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[delivery_order_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[delivery_orders] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[delivery_orders] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_settings') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[delivery_settings] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_settings') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[delivery_settings] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.document_counters') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[document_counters] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.document_counters') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[document_counters] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.item_daily_sales') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[item_daily_sales] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.item_daily_sales') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[item_daily_sales] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[ItemBarcodes] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[ItemBarcodes] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[items] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[items] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Locations') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[Locations] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Locations') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[Locations] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[ManufacturerLegacyCodes] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[ManufacturerLegacyCodes] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Manufacturers') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[Manufacturers] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Manufacturers') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[Manufacturers] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.notification_deliveries') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[notification_deliveries] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.notification_deliveries') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[notification_deliveries] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.offers') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[offers] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.offers') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[offers] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.payments') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[payments] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.payments') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[payments] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[pos] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[pos] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_item') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[pos_item] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_item') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[pos_item] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_payment') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[pos_payment] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_payment') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[pos_payment] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[pos_return] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[pos_return] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return_item') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[pos_return_item] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return_item') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[pos_return_item] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[purchase_invoices] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[purchase_invoices] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[purchase_lines] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[purchase_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_lines') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[purchase_order_lines] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_lines') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[purchase_order_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_sources') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[purchase_order_sources] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_sources') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[purchase_order_sources] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_orders') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[purchase_orders] ALTER COLUMN [createdBy] NVARCHAR(30) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_orders') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[purchase_orders] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[receiving_backup_events] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[receiving_backup_events] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_policies') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[replenishment_policies] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_policies') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[replenishment_policies] ALTER COLUMN [updatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_request_lines') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[replenishment_request_lines] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_request_lines') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[replenishment_request_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_requests') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[replenishment_requests] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_requests') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[replenishment_requests] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_lines') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[return_lines] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_lines') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[return_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[return_records] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[return_records] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sale_lines') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[sale_lines] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sale_lines') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[sale_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[sales] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[sales] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[shift] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[shift] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_count_detail') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[shift_cash_count_detail] ALTER COLUMN [CreatedBy] NVARCHAR(30) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_count_detail') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[shift_cash_count_detail] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_movement') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[shift_cash_movement] ALTER COLUMN [CreatedBy] NVARCHAR(30) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_movement') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[shift_cash_movement] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_closing_payment') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[shift_closing_payment] ALTER COLUMN [CreatedBy] NVARCHAR(30) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_closing_payment') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[shift_closing_payment] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[stock_transfer_lines] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[stock_transfer_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[stock_transfers] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[stock_transfers] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[UnitLegacyCodes] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[UnitLegacyCodes] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Units') AND name = N'CreatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[Units] ALTER COLUMN [CreatedBy] NVARCHAR(30) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Units') AND name = N'UpdatedBy' AND max_length = 200)
    ALTER TABLE [dbo].[Units] ALTER COLUMN [UpdatedBy] NVARCHAR(30) NULL;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
SET ARITHABORT ON;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Units') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[Units] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Units') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[Units] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[UnitLegacyCodes] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[UnitLegacyCodes] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[stock_transfers] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[stock_transfers] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[stock_transfer_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[stock_transfer_lines] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_closing_payment') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[shift_closing_payment] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_closing_payment') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[shift_closing_payment] ALTER COLUMN [CreatedBy] NVARCHAR(100) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_movement') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[shift_cash_movement] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_movement') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[shift_cash_movement] ALTER COLUMN [CreatedBy] NVARCHAR(100) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_count_detail') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[shift_cash_count_detail] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_count_detail') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[shift_cash_count_detail] ALTER COLUMN [CreatedBy] NVARCHAR(100) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[shift] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[shift] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[sales] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[sales] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sale_lines') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[sale_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sale_lines') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[sale_lines] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[return_records] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[return_records] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_lines') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[return_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_lines') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[return_lines] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_requests') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[replenishment_requests] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_requests') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[replenishment_requests] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_request_lines') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[replenishment_request_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_request_lines') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[replenishment_request_lines] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_policies') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[replenishment_policies] ALTER COLUMN [updatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_policies') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[replenishment_policies] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[receiving_backup_events] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[receiving_backup_events] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_orders') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[purchase_orders] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_orders') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[purchase_orders] ALTER COLUMN [createdBy] NVARCHAR(100) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_sources') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[purchase_order_sources] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_sources') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[purchase_order_sources] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_lines') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[purchase_order_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_lines') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[purchase_order_lines] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[purchase_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[purchase_lines] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[purchase_invoices] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[purchase_invoices] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return_item') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[pos_return_item] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return_item') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[pos_return_item] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[pos_return] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[pos_return] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_payment') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[pos_payment] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_payment') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[pos_payment] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_item') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[pos_item] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_item') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[pos_item] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[pos] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[pos] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.payments') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[payments] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.payments') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[payments] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.offers') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[offers] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.offers') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[offers] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.notification_deliveries') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[notification_deliveries] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.notification_deliveries') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[notification_deliveries] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Manufacturers') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[Manufacturers] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Manufacturers') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[Manufacturers] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[ManufacturerLegacyCodes] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[ManufacturerLegacyCodes] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Locations') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[Locations] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Locations') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[Locations] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[items] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[items] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[ItemBarcodes] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[ItemBarcodes] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.item_daily_sales') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[item_daily_sales] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.item_daily_sales') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[item_daily_sales] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.document_counters') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[document_counters] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.document_counters') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[document_counters] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_settings') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[delivery_settings] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_settings') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[delivery_settings] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[delivery_orders] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[delivery_orders] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[delivery_order_lines] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[delivery_order_lines] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CustVendor') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[CustVendor] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CustVendor') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[CustVendor] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.couriers') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[couriers] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.couriers') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[couriers] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.commission_item') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[commission_item] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.commission_item') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[commission_item] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Categories') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[Categories] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Categories') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[Categories] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CatalogueVersion') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[CatalogueVersion] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CatalogueVersion') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[CatalogueVersion] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[cashier] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[cashier] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cash_session') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[cash_session] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cash_session') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[cash_session] ALTER COLUMN [CreatedBy] NVARCHAR(100) NOT NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BrandMaster') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[BrandMaster] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BrandMaster') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[BrandMaster] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[branches] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[branches] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'UpdatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[batches] ALTER COLUMN [UpdatedBy] NVARCHAR(100) NULL;
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'CreatedBy' AND max_length = 60)
    ALTER TABLE [dbo].[batches] ALTER COLUMN [CreatedBy] NVARCHAR(100) NULL;
");
        }
    }
}
