using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dotnetpos.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditUserIds : Migration
    {
        // CreatedById/UpdatedById INT FKs to dbo.cashier(Id) beside the NVARCHAR(30)
        // username snapshots (shadow properties, stamped by AuditSaveChangesInterceptor).
        // Guarded: columns/FKs/indexes already added by the shared Prisma migration
        // (20261210140000_audit_user_ids) make this a no-op here; on a fresh database
        // the statements recreate them. History tables and items_<hash> shadows excluded.
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.batches', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'CreatedById')
    ALTER TABLE [dbo].[batches] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.batches', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[batches] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.batches', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_batches_createdBy_cashier')
    ALTER TABLE [dbo].[batches] ADD CONSTRAINT [FK_batches_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.batches', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_batches_updatedBy_cashier')
    ALTER TABLE [dbo].[batches] ADD CONSTRAINT [FK_batches_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.batches', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'IX_batches_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_batches_CreatedById] ON [dbo].[batches]([CreatedById]);
IF OBJECT_ID(N'dbo.batches', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'IX_batches_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_batches_UpdatedById] ON [dbo].[batches]([UpdatedById]);
IF OBJECT_ID(N'dbo.branches', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'CreatedById')
    ALTER TABLE [dbo].[branches] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.branches', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[branches] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.branches', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_branches_createdBy_cashier')
    ALTER TABLE [dbo].[branches] ADD CONSTRAINT [FK_branches_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.branches', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_branches_updatedBy_cashier')
    ALTER TABLE [dbo].[branches] ADD CONSTRAINT [FK_branches_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.branches', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'IX_branches_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_branches_CreatedById] ON [dbo].[branches]([CreatedById]);
IF OBJECT_ID(N'dbo.branches', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'IX_branches_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_branches_UpdatedById] ON [dbo].[branches]([UpdatedById]);
IF OBJECT_ID(N'dbo.BrandMaster', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BrandMaster') AND name = N'CreatedById')
    ALTER TABLE [dbo].[BrandMaster] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.BrandMaster', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BrandMaster') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[BrandMaster] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.BrandMaster', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_BrandMaster_createdBy_cashier')
    ALTER TABLE [dbo].[BrandMaster] ADD CONSTRAINT [FK_BrandMaster_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.BrandMaster', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_BrandMaster_updatedBy_cashier')
    ALTER TABLE [dbo].[BrandMaster] ADD CONSTRAINT [FK_BrandMaster_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.BrandMaster', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BrandMaster') AND name = N'IX_BrandMaster_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_BrandMaster_CreatedById] ON [dbo].[BrandMaster]([CreatedById]);
IF OBJECT_ID(N'dbo.BrandMaster', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BrandMaster') AND name = N'IX_BrandMaster_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_BrandMaster_UpdatedById] ON [dbo].[BrandMaster]([UpdatedById]);
IF OBJECT_ID(N'dbo.cash_session', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cash_session') AND name = N'CreatedById')
    ALTER TABLE [dbo].[cash_session] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.cash_session', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cash_session') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[cash_session] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.cash_session', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_cash_session_createdBy_cashier')
    ALTER TABLE [dbo].[cash_session] ADD CONSTRAINT [FK_cash_session_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.cash_session', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_cash_session_updatedBy_cashier')
    ALTER TABLE [dbo].[cash_session] ADD CONSTRAINT [FK_cash_session_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.cash_session', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.cash_session') AND name = N'IX_cash_session_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_cash_session_CreatedById] ON [dbo].[cash_session]([CreatedById]);
IF OBJECT_ID(N'dbo.cash_session', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.cash_session') AND name = N'IX_cash_session_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_cash_session_UpdatedById] ON [dbo].[cash_session]([UpdatedById]);
IF OBJECT_ID(N'dbo.cashier', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'CreatedById')
    ALTER TABLE [dbo].[cashier] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.cashier', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[cashier] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.cashier', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_cashier_createdBy_cashier')
    ALTER TABLE [dbo].[cashier] ADD CONSTRAINT [FK_cashier_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.cashier', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_cashier_updatedBy_cashier')
    ALTER TABLE [dbo].[cashier] ADD CONSTRAINT [FK_cashier_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.cashier', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'IX_cashier_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_cashier_CreatedById] ON [dbo].[cashier]([CreatedById]);
IF OBJECT_ID(N'dbo.cashier', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'IX_cashier_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_cashier_UpdatedById] ON [dbo].[cashier]([UpdatedById]);
IF OBJECT_ID(N'dbo.CatalogueVersion', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CatalogueVersion') AND name = N'CreatedById')
    ALTER TABLE [dbo].[CatalogueVersion] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.CatalogueVersion', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CatalogueVersion') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[CatalogueVersion] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.CatalogueVersion', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CatalogueVersion_createdBy_cashier')
    ALTER TABLE [dbo].[CatalogueVersion] ADD CONSTRAINT [FK_CatalogueVersion_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.CatalogueVersion', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CatalogueVersion_updatedBy_cashier')
    ALTER TABLE [dbo].[CatalogueVersion] ADD CONSTRAINT [FK_CatalogueVersion_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.CatalogueVersion', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CatalogueVersion') AND name = N'IX_CatalogueVersion_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_CatalogueVersion_CreatedById] ON [dbo].[CatalogueVersion]([CreatedById]);
IF OBJECT_ID(N'dbo.CatalogueVersion', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CatalogueVersion') AND name = N'IX_CatalogueVersion_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_CatalogueVersion_UpdatedById] ON [dbo].[CatalogueVersion]([UpdatedById]);
IF OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Categories') AND name = N'CreatedById')
    ALTER TABLE [dbo].[Categories] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Categories') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[Categories] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Categories_createdBy_cashier')
    ALTER TABLE [dbo].[Categories] ADD CONSTRAINT [FK_Categories_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Categories_updatedBy_cashier')
    ALTER TABLE [dbo].[Categories] ADD CONSTRAINT [FK_Categories_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Categories') AND name = N'IX_Categories_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_Categories_CreatedById] ON [dbo].[Categories]([CreatedById]);
IF OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Categories') AND name = N'IX_Categories_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_Categories_UpdatedById] ON [dbo].[Categories]([UpdatedById]);
IF OBJECT_ID(N'dbo.commission_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.commission_item') AND name = N'CreatedById')
    ALTER TABLE [dbo].[commission_item] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.commission_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.commission_item') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[commission_item] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.commission_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_commission_item_createdBy_cashier')
    ALTER TABLE [dbo].[commission_item] ADD CONSTRAINT [FK_commission_item_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.commission_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_commission_item_updatedBy_cashier')
    ALTER TABLE [dbo].[commission_item] ADD CONSTRAINT [FK_commission_item_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.commission_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.commission_item') AND name = N'IX_commission_item_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_commission_item_CreatedById] ON [dbo].[commission_item]([CreatedById]);
IF OBJECT_ID(N'dbo.commission_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.commission_item') AND name = N'IX_commission_item_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_commission_item_UpdatedById] ON [dbo].[commission_item]([UpdatedById]);
IF OBJECT_ID(N'dbo.couriers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.couriers') AND name = N'CreatedById')
    ALTER TABLE [dbo].[couriers] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.couriers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.couriers') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[couriers] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.couriers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_couriers_createdBy_cashier')
    ALTER TABLE [dbo].[couriers] ADD CONSTRAINT [FK_couriers_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.couriers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_couriers_updatedBy_cashier')
    ALTER TABLE [dbo].[couriers] ADD CONSTRAINT [FK_couriers_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.couriers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.couriers') AND name = N'IX_couriers_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_couriers_CreatedById] ON [dbo].[couriers]([CreatedById]);
IF OBJECT_ID(N'dbo.couriers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.couriers') AND name = N'IX_couriers_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_couriers_UpdatedById] ON [dbo].[couriers]([UpdatedById]);
IF OBJECT_ID(N'dbo.CustVendor', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CustVendor') AND name = N'CreatedById')
    ALTER TABLE [dbo].[CustVendor] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.CustVendor', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CustVendor') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[CustVendor] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.CustVendor', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CustVendor_createdBy_cashier')
    ALTER TABLE [dbo].[CustVendor] ADD CONSTRAINT [FK_CustVendor_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.CustVendor', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CustVendor_updatedBy_cashier')
    ALTER TABLE [dbo].[CustVendor] ADD CONSTRAINT [FK_CustVendor_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.CustVendor', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CustVendor') AND name = N'IX_CustVendor_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_CustVendor_CreatedById] ON [dbo].[CustVendor]([CreatedById]);
IF OBJECT_ID(N'dbo.CustVendor', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CustVendor') AND name = N'IX_CustVendor_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_CustVendor_UpdatedById] ON [dbo].[CustVendor]([UpdatedById]);
IF OBJECT_ID(N'dbo.delivery_order_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND name = N'CreatedById')
    ALTER TABLE [dbo].[delivery_order_lines] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.delivery_order_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[delivery_order_lines] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.delivery_order_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_order_lines_createdBy_cashier')
    ALTER TABLE [dbo].[delivery_order_lines] ADD CONSTRAINT [FK_delivery_order_lines_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.delivery_order_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_order_lines_updatedBy_cashier')
    ALTER TABLE [dbo].[delivery_order_lines] ADD CONSTRAINT [FK_delivery_order_lines_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.delivery_order_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND name = N'IX_delivery_order_lines_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_delivery_order_lines_CreatedById] ON [dbo].[delivery_order_lines]([CreatedById]);
IF OBJECT_ID(N'dbo.delivery_order_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND name = N'IX_delivery_order_lines_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_delivery_order_lines_UpdatedById] ON [dbo].[delivery_order_lines]([UpdatedById]);
IF OBJECT_ID(N'dbo.delivery_orders', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'CreatedById')
    ALTER TABLE [dbo].[delivery_orders] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.delivery_orders', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[delivery_orders] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.delivery_orders', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_orders_createdBy_cashier')
    ALTER TABLE [dbo].[delivery_orders] ADD CONSTRAINT [FK_delivery_orders_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.delivery_orders', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_orders_updatedBy_cashier')
    ALTER TABLE [dbo].[delivery_orders] ADD CONSTRAINT [FK_delivery_orders_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.delivery_orders', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'IX_delivery_orders_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_delivery_orders_CreatedById] ON [dbo].[delivery_orders]([CreatedById]);
IF OBJECT_ID(N'dbo.delivery_orders', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'IX_delivery_orders_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_delivery_orders_UpdatedById] ON [dbo].[delivery_orders]([UpdatedById]);
IF OBJECT_ID(N'dbo.delivery_settings', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_settings') AND name = N'CreatedById')
    ALTER TABLE [dbo].[delivery_settings] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.delivery_settings', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_settings') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[delivery_settings] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.delivery_settings', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_settings_createdBy_cashier')
    ALTER TABLE [dbo].[delivery_settings] ADD CONSTRAINT [FK_delivery_settings_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.delivery_settings', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_settings_updatedBy_cashier')
    ALTER TABLE [dbo].[delivery_settings] ADD CONSTRAINT [FK_delivery_settings_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.delivery_settings', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_settings') AND name = N'IX_delivery_settings_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_delivery_settings_CreatedById] ON [dbo].[delivery_settings]([CreatedById]);
IF OBJECT_ID(N'dbo.delivery_settings', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_settings') AND name = N'IX_delivery_settings_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_delivery_settings_UpdatedById] ON [dbo].[delivery_settings]([UpdatedById]);
IF OBJECT_ID(N'dbo.document_counters', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.document_counters') AND name = N'CreatedById')
    ALTER TABLE [dbo].[document_counters] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.document_counters', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.document_counters') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[document_counters] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.document_counters', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_document_counters_createdBy_cashier')
    ALTER TABLE [dbo].[document_counters] ADD CONSTRAINT [FK_document_counters_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.document_counters', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_document_counters_updatedBy_cashier')
    ALTER TABLE [dbo].[document_counters] ADD CONSTRAINT [FK_document_counters_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.document_counters', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.document_counters') AND name = N'IX_document_counters_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_document_counters_CreatedById] ON [dbo].[document_counters]([CreatedById]);
IF OBJECT_ID(N'dbo.document_counters', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.document_counters') AND name = N'IX_document_counters_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_document_counters_UpdatedById] ON [dbo].[document_counters]([UpdatedById]);
IF OBJECT_ID(N'dbo.item_daily_sales', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.item_daily_sales') AND name = N'CreatedById')
    ALTER TABLE [dbo].[item_daily_sales] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.item_daily_sales', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.item_daily_sales') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[item_daily_sales] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.item_daily_sales', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_item_daily_sales_createdBy_cashier')
    ALTER TABLE [dbo].[item_daily_sales] ADD CONSTRAINT [FK_item_daily_sales_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.item_daily_sales', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_item_daily_sales_updatedBy_cashier')
    ALTER TABLE [dbo].[item_daily_sales] ADD CONSTRAINT [FK_item_daily_sales_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.item_daily_sales', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.item_daily_sales') AND name = N'IX_item_daily_sales_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_item_daily_sales_CreatedById] ON [dbo].[item_daily_sales]([CreatedById]);
IF OBJECT_ID(N'dbo.item_daily_sales', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.item_daily_sales') AND name = N'IX_item_daily_sales_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_item_daily_sales_UpdatedById] ON [dbo].[item_daily_sales]([UpdatedById]);
IF OBJECT_ID(N'dbo.ItemBarcodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND name = N'CreatedById')
    ALTER TABLE [dbo].[ItemBarcodes] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.ItemBarcodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[ItemBarcodes] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.ItemBarcodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ItemBarcodes_createdBy_cashier')
    ALTER TABLE [dbo].[ItemBarcodes] ADD CONSTRAINT [FK_ItemBarcodes_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.ItemBarcodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ItemBarcodes_updatedBy_cashier')
    ALTER TABLE [dbo].[ItemBarcodes] ADD CONSTRAINT [FK_ItemBarcodes_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.ItemBarcodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND name = N'IX_ItemBarcodes_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_ItemBarcodes_CreatedById] ON [dbo].[ItemBarcodes]([CreatedById]);
IF OBJECT_ID(N'dbo.ItemBarcodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND name = N'IX_ItemBarcodes_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_ItemBarcodes_UpdatedById] ON [dbo].[ItemBarcodes]([UpdatedById]);
IF OBJECT_ID(N'dbo.items', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'CreatedById')
    ALTER TABLE [dbo].[items] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.items', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[items] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.items', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_items_createdBy_cashier')
    ALTER TABLE [dbo].[items] ADD CONSTRAINT [FK_items_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.items', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_items_updatedBy_cashier')
    ALTER TABLE [dbo].[items] ADD CONSTRAINT [FK_items_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.items', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'IX_items_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_items_CreatedById] ON [dbo].[items]([CreatedById]);
IF OBJECT_ID(N'dbo.items', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'IX_items_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_items_UpdatedById] ON [dbo].[items]([UpdatedById]);
IF OBJECT_ID(N'dbo.Locations', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Locations') AND name = N'CreatedById')
    ALTER TABLE [dbo].[Locations] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.Locations', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Locations') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[Locations] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.Locations', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Locations_createdBy_cashier')
    ALTER TABLE [dbo].[Locations] ADD CONSTRAINT [FK_Locations_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.Locations', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Locations_updatedBy_cashier')
    ALTER TABLE [dbo].[Locations] ADD CONSTRAINT [FK_Locations_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.Locations', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Locations') AND name = N'IX_Locations_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_Locations_CreatedById] ON [dbo].[Locations]([CreatedById]);
IF OBJECT_ID(N'dbo.Locations', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Locations') AND name = N'IX_Locations_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_Locations_UpdatedById] ON [dbo].[Locations]([UpdatedById]);
IF OBJECT_ID(N'dbo.ManufacturerLegacyCodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND name = N'CreatedById')
    ALTER TABLE [dbo].[ManufacturerLegacyCodes] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.ManufacturerLegacyCodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[ManufacturerLegacyCodes] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.ManufacturerLegacyCodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ManufacturerLegacyCodes_createdBy_cashier')
    ALTER TABLE [dbo].[ManufacturerLegacyCodes] ADD CONSTRAINT [FK_ManufacturerLegacyCodes_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.ManufacturerLegacyCodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ManufacturerLegacyCodes_updatedBy_cashier')
    ALTER TABLE [dbo].[ManufacturerLegacyCodes] ADD CONSTRAINT [FK_ManufacturerLegacyCodes_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.ManufacturerLegacyCodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND name = N'IX_ManufacturerLegacyCodes_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_ManufacturerLegacyCodes_CreatedById] ON [dbo].[ManufacturerLegacyCodes]([CreatedById]);
IF OBJECT_ID(N'dbo.ManufacturerLegacyCodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND name = N'IX_ManufacturerLegacyCodes_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_ManufacturerLegacyCodes_UpdatedById] ON [dbo].[ManufacturerLegacyCodes]([UpdatedById]);
IF OBJECT_ID(N'dbo.Manufacturers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Manufacturers') AND name = N'CreatedById')
    ALTER TABLE [dbo].[Manufacturers] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.Manufacturers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Manufacturers') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[Manufacturers] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.Manufacturers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Manufacturers_createdBy_cashier')
    ALTER TABLE [dbo].[Manufacturers] ADD CONSTRAINT [FK_Manufacturers_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.Manufacturers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Manufacturers_updatedBy_cashier')
    ALTER TABLE [dbo].[Manufacturers] ADD CONSTRAINT [FK_Manufacturers_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.Manufacturers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Manufacturers') AND name = N'IX_Manufacturers_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_Manufacturers_CreatedById] ON [dbo].[Manufacturers]([CreatedById]);
IF OBJECT_ID(N'dbo.Manufacturers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Manufacturers') AND name = N'IX_Manufacturers_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_Manufacturers_UpdatedById] ON [dbo].[Manufacturers]([UpdatedById]);
IF OBJECT_ID(N'dbo.notification_deliveries', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.notification_deliveries') AND name = N'CreatedById')
    ALTER TABLE [dbo].[notification_deliveries] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.notification_deliveries', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.notification_deliveries') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[notification_deliveries] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.notification_deliveries', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_notification_deliveries_createdBy_cashier')
    ALTER TABLE [dbo].[notification_deliveries] ADD CONSTRAINT [FK_notification_deliveries_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.notification_deliveries', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_notification_deliveries_updatedBy_cashier')
    ALTER TABLE [dbo].[notification_deliveries] ADD CONSTRAINT [FK_notification_deliveries_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.notification_deliveries', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.notification_deliveries') AND name = N'IX_notification_deliveries_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_notification_deliveries_CreatedById] ON [dbo].[notification_deliveries]([CreatedById]);
IF OBJECT_ID(N'dbo.notification_deliveries', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.notification_deliveries') AND name = N'IX_notification_deliveries_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_notification_deliveries_UpdatedById] ON [dbo].[notification_deliveries]([UpdatedById]);
IF OBJECT_ID(N'dbo.offers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.offers') AND name = N'CreatedById')
    ALTER TABLE [dbo].[offers] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.offers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.offers') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[offers] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.offers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_offers_createdBy_cashier')
    ALTER TABLE [dbo].[offers] ADD CONSTRAINT [FK_offers_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.offers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_offers_updatedBy_cashier')
    ALTER TABLE [dbo].[offers] ADD CONSTRAINT [FK_offers_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.offers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.offers') AND name = N'IX_offers_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_offers_CreatedById] ON [dbo].[offers]([CreatedById]);
IF OBJECT_ID(N'dbo.offers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.offers') AND name = N'IX_offers_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_offers_UpdatedById] ON [dbo].[offers]([UpdatedById]);
IF OBJECT_ID(N'dbo.payments', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.payments') AND name = N'CreatedById')
    ALTER TABLE [dbo].[payments] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.payments', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.payments') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[payments] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.payments', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_payments_createdBy_cashier')
    ALTER TABLE [dbo].[payments] ADD CONSTRAINT [FK_payments_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.payments', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_payments_updatedBy_cashier')
    ALTER TABLE [dbo].[payments] ADD CONSTRAINT [FK_payments_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.payments', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.payments') AND name = N'IX_payments_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_payments_CreatedById] ON [dbo].[payments]([CreatedById]);
IF OBJECT_ID(N'dbo.payments', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.payments') AND name = N'IX_payments_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_payments_UpdatedById] ON [dbo].[payments]([UpdatedById]);
IF OBJECT_ID(N'dbo.pos', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos') AND name = N'CreatedById')
    ALTER TABLE [dbo].[pos] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.pos', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[pos] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.pos', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_createdBy_cashier')
    ALTER TABLE [dbo].[pos] ADD CONSTRAINT [FK_pos_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.pos', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_updatedBy_cashier')
    ALTER TABLE [dbo].[pos] ADD CONSTRAINT [FK_pos_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.pos', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos') AND name = N'IX_pos_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_pos_CreatedById] ON [dbo].[pos]([CreatedById]);
IF OBJECT_ID(N'dbo.pos', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos') AND name = N'IX_pos_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_pos_UpdatedById] ON [dbo].[pos]([UpdatedById]);
IF OBJECT_ID(N'dbo.pos_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_item') AND name = N'CreatedById')
    ALTER TABLE [dbo].[pos_item] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.pos_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_item') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[pos_item] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.pos_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_item_createdBy_cashier')
    ALTER TABLE [dbo].[pos_item] ADD CONSTRAINT [FK_pos_item_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.pos_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_item_updatedBy_cashier')
    ALTER TABLE [dbo].[pos_item] ADD CONSTRAINT [FK_pos_item_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.pos_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_item') AND name = N'IX_pos_item_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_pos_item_CreatedById] ON [dbo].[pos_item]([CreatedById]);
IF OBJECT_ID(N'dbo.pos_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_item') AND name = N'IX_pos_item_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_pos_item_UpdatedById] ON [dbo].[pos_item]([UpdatedById]);
IF OBJECT_ID(N'dbo.pos_payment', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_payment') AND name = N'CreatedById')
    ALTER TABLE [dbo].[pos_payment] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.pos_payment', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_payment') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[pos_payment] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.pos_payment', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_payment_createdBy_cashier')
    ALTER TABLE [dbo].[pos_payment] ADD CONSTRAINT [FK_pos_payment_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.pos_payment', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_payment_updatedBy_cashier')
    ALTER TABLE [dbo].[pos_payment] ADD CONSTRAINT [FK_pos_payment_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.pos_payment', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_payment') AND name = N'IX_pos_payment_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_pos_payment_CreatedById] ON [dbo].[pos_payment]([CreatedById]);
IF OBJECT_ID(N'dbo.pos_payment', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_payment') AND name = N'IX_pos_payment_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_pos_payment_UpdatedById] ON [dbo].[pos_payment]([UpdatedById]);
IF OBJECT_ID(N'dbo.pos_return', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return') AND name = N'CreatedById')
    ALTER TABLE [dbo].[pos_return] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.pos_return', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[pos_return] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.pos_return', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_return_createdBy_cashier')
    ALTER TABLE [dbo].[pos_return] ADD CONSTRAINT [FK_pos_return_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.pos_return', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_return_updatedBy_cashier')
    ALTER TABLE [dbo].[pos_return] ADD CONSTRAINT [FK_pos_return_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.pos_return', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_return') AND name = N'IX_pos_return_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_pos_return_CreatedById] ON [dbo].[pos_return]([CreatedById]);
IF OBJECT_ID(N'dbo.pos_return', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_return') AND name = N'IX_pos_return_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_pos_return_UpdatedById] ON [dbo].[pos_return]([UpdatedById]);
IF OBJECT_ID(N'dbo.pos_return_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return_item') AND name = N'CreatedById')
    ALTER TABLE [dbo].[pos_return_item] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.pos_return_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return_item') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[pos_return_item] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.pos_return_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_return_item_createdBy_cashier')
    ALTER TABLE [dbo].[pos_return_item] ADD CONSTRAINT [FK_pos_return_item_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.pos_return_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_return_item_updatedBy_cashier')
    ALTER TABLE [dbo].[pos_return_item] ADD CONSTRAINT [FK_pos_return_item_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.pos_return_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_return_item') AND name = N'IX_pos_return_item_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_pos_return_item_CreatedById] ON [dbo].[pos_return_item]([CreatedById]);
IF OBJECT_ID(N'dbo.pos_return_item', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_return_item') AND name = N'IX_pos_return_item_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_pos_return_item_UpdatedById] ON [dbo].[pos_return_item]([UpdatedById]);
IF OBJECT_ID(N'dbo.purchase_invoices', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'CreatedById')
    ALTER TABLE [dbo].[purchase_invoices] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.purchase_invoices', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[purchase_invoices] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.purchase_invoices', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_invoices_createdBy_cashier')
    ALTER TABLE [dbo].[purchase_invoices] ADD CONSTRAINT [FK_purchase_invoices_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.purchase_invoices', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_invoices_updatedBy_cashier')
    ALTER TABLE [dbo].[purchase_invoices] ADD CONSTRAINT [FK_purchase_invoices_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.purchase_invoices', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'IX_purchase_invoices_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_purchase_invoices_CreatedById] ON [dbo].[purchase_invoices]([CreatedById]);
IF OBJECT_ID(N'dbo.purchase_invoices', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'IX_purchase_invoices_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_purchase_invoices_UpdatedById] ON [dbo].[purchase_invoices]([UpdatedById]);
IF OBJECT_ID(N'dbo.purchase_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'CreatedById')
    ALTER TABLE [dbo].[purchase_lines] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.purchase_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[purchase_lines] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.purchase_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_lines_createdBy_cashier')
    ALTER TABLE [dbo].[purchase_lines] ADD CONSTRAINT [FK_purchase_lines_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.purchase_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_lines_updatedBy_cashier')
    ALTER TABLE [dbo].[purchase_lines] ADD CONSTRAINT [FK_purchase_lines_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.purchase_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'IX_purchase_lines_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_purchase_lines_CreatedById] ON [dbo].[purchase_lines]([CreatedById]);
IF OBJECT_ID(N'dbo.purchase_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'IX_purchase_lines_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_purchase_lines_UpdatedById] ON [dbo].[purchase_lines]([UpdatedById]);
IF OBJECT_ID(N'dbo.purchase_order_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_lines') AND name = N'CreatedById')
    ALTER TABLE [dbo].[purchase_order_lines] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.purchase_order_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_lines') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[purchase_order_lines] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.purchase_order_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_order_lines_createdBy_cashier')
    ALTER TABLE [dbo].[purchase_order_lines] ADD CONSTRAINT [FK_purchase_order_lines_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.purchase_order_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_order_lines_updatedBy_cashier')
    ALTER TABLE [dbo].[purchase_order_lines] ADD CONSTRAINT [FK_purchase_order_lines_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.purchase_order_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_order_lines') AND name = N'IX_purchase_order_lines_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_purchase_order_lines_CreatedById] ON [dbo].[purchase_order_lines]([CreatedById]);
IF OBJECT_ID(N'dbo.purchase_order_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_order_lines') AND name = N'IX_purchase_order_lines_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_purchase_order_lines_UpdatedById] ON [dbo].[purchase_order_lines]([UpdatedById]);
IF OBJECT_ID(N'dbo.purchase_order_sources', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_sources') AND name = N'CreatedById')
    ALTER TABLE [dbo].[purchase_order_sources] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.purchase_order_sources', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_sources') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[purchase_order_sources] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.purchase_order_sources', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_order_sources_createdBy_cashier')
    ALTER TABLE [dbo].[purchase_order_sources] ADD CONSTRAINT [FK_purchase_order_sources_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.purchase_order_sources', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_order_sources_updatedBy_cashier')
    ALTER TABLE [dbo].[purchase_order_sources] ADD CONSTRAINT [FK_purchase_order_sources_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.purchase_order_sources', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_order_sources') AND name = N'IX_purchase_order_sources_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_purchase_order_sources_CreatedById] ON [dbo].[purchase_order_sources]([CreatedById]);
IF OBJECT_ID(N'dbo.purchase_order_sources', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_order_sources') AND name = N'IX_purchase_order_sources_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_purchase_order_sources_UpdatedById] ON [dbo].[purchase_order_sources]([UpdatedById]);
IF OBJECT_ID(N'dbo.purchase_orders', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_orders') AND name = N'CreatedById')
    ALTER TABLE [dbo].[purchase_orders] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.purchase_orders', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_orders') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[purchase_orders] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.purchase_orders', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_orders_createdBy_cashier')
    ALTER TABLE [dbo].[purchase_orders] ADD CONSTRAINT [FK_purchase_orders_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.purchase_orders', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_orders_updatedBy_cashier')
    ALTER TABLE [dbo].[purchase_orders] ADD CONSTRAINT [FK_purchase_orders_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.purchase_orders', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_orders') AND name = N'IX_purchase_orders_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_purchase_orders_CreatedById] ON [dbo].[purchase_orders]([CreatedById]);
IF OBJECT_ID(N'dbo.purchase_orders', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_orders') AND name = N'IX_purchase_orders_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_purchase_orders_UpdatedById] ON [dbo].[purchase_orders]([UpdatedById]);
IF OBJECT_ID(N'dbo.receiving_backup_events', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'CreatedById')
    ALTER TABLE [dbo].[receiving_backup_events] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.receiving_backup_events', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[receiving_backup_events] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.receiving_backup_events', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_receiving_backup_events_createdBy_cashier')
    ALTER TABLE [dbo].[receiving_backup_events] ADD CONSTRAINT [FK_receiving_backup_events_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.receiving_backup_events', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_receiving_backup_events_updatedBy_cashier')
    ALTER TABLE [dbo].[receiving_backup_events] ADD CONSTRAINT [FK_receiving_backup_events_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.receiving_backup_events', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'IX_receiving_backup_events_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_receiving_backup_events_CreatedById] ON [dbo].[receiving_backup_events]([CreatedById]);
IF OBJECT_ID(N'dbo.receiving_backup_events', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'IX_receiving_backup_events_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_receiving_backup_events_UpdatedById] ON [dbo].[receiving_backup_events]([UpdatedById]);
IF OBJECT_ID(N'dbo.replenishment_policies', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_policies') AND name = N'CreatedById')
    ALTER TABLE [dbo].[replenishment_policies] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.replenishment_policies', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_policies') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[replenishment_policies] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.replenishment_policies', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_replenishment_policies_createdBy_cashier')
    ALTER TABLE [dbo].[replenishment_policies] ADD CONSTRAINT [FK_replenishment_policies_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.replenishment_policies', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_replenishment_policies_updatedBy_cashier')
    ALTER TABLE [dbo].[replenishment_policies] ADD CONSTRAINT [FK_replenishment_policies_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.replenishment_policies', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.replenishment_policies') AND name = N'IX_replenishment_policies_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_replenishment_policies_CreatedById] ON [dbo].[replenishment_policies]([CreatedById]);
IF OBJECT_ID(N'dbo.replenishment_policies', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.replenishment_policies') AND name = N'IX_replenishment_policies_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_replenishment_policies_UpdatedById] ON [dbo].[replenishment_policies]([UpdatedById]);
IF OBJECT_ID(N'dbo.replenishment_request_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_request_lines') AND name = N'CreatedById')
    ALTER TABLE [dbo].[replenishment_request_lines] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.replenishment_request_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_request_lines') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[replenishment_request_lines] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.replenishment_request_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_replenishment_request_lines_createdBy_cashier')
    ALTER TABLE [dbo].[replenishment_request_lines] ADD CONSTRAINT [FK_replenishment_request_lines_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.replenishment_request_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_replenishment_request_lines_updatedBy_cashier')
    ALTER TABLE [dbo].[replenishment_request_lines] ADD CONSTRAINT [FK_replenishment_request_lines_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.replenishment_request_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.replenishment_request_lines') AND name = N'IX_replenishment_request_lines_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_replenishment_request_lines_CreatedById] ON [dbo].[replenishment_request_lines]([CreatedById]);
IF OBJECT_ID(N'dbo.replenishment_request_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.replenishment_request_lines') AND name = N'IX_replenishment_request_lines_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_replenishment_request_lines_UpdatedById] ON [dbo].[replenishment_request_lines]([UpdatedById]);
IF OBJECT_ID(N'dbo.replenishment_requests', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_requests') AND name = N'CreatedById')
    ALTER TABLE [dbo].[replenishment_requests] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.replenishment_requests', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_requests') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[replenishment_requests] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.replenishment_requests', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_replenishment_requests_createdBy_cashier')
    ALTER TABLE [dbo].[replenishment_requests] ADD CONSTRAINT [FK_replenishment_requests_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.replenishment_requests', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_replenishment_requests_updatedBy_cashier')
    ALTER TABLE [dbo].[replenishment_requests] ADD CONSTRAINT [FK_replenishment_requests_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.replenishment_requests', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.replenishment_requests') AND name = N'IX_replenishment_requests_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_replenishment_requests_CreatedById] ON [dbo].[replenishment_requests]([CreatedById]);
IF OBJECT_ID(N'dbo.replenishment_requests', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.replenishment_requests') AND name = N'IX_replenishment_requests_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_replenishment_requests_UpdatedById] ON [dbo].[replenishment_requests]([UpdatedById]);
IF OBJECT_ID(N'dbo.return_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_lines') AND name = N'CreatedById')
    ALTER TABLE [dbo].[return_lines] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.return_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_lines') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[return_lines] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.return_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_return_lines_createdBy_cashier')
    ALTER TABLE [dbo].[return_lines] ADD CONSTRAINT [FK_return_lines_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.return_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_return_lines_updatedBy_cashier')
    ALTER TABLE [dbo].[return_lines] ADD CONSTRAINT [FK_return_lines_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.return_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.return_lines') AND name = N'IX_return_lines_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_return_lines_CreatedById] ON [dbo].[return_lines]([CreatedById]);
IF OBJECT_ID(N'dbo.return_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.return_lines') AND name = N'IX_return_lines_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_return_lines_UpdatedById] ON [dbo].[return_lines]([UpdatedById]);
IF OBJECT_ID(N'dbo.return_records', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'CreatedById')
    ALTER TABLE [dbo].[return_records] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.return_records', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[return_records] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.return_records', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_return_records_createdBy_cashier')
    ALTER TABLE [dbo].[return_records] ADD CONSTRAINT [FK_return_records_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.return_records', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_return_records_updatedBy_cashier')
    ALTER TABLE [dbo].[return_records] ADD CONSTRAINT [FK_return_records_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.return_records', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'IX_return_records_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_return_records_CreatedById] ON [dbo].[return_records]([CreatedById]);
IF OBJECT_ID(N'dbo.return_records', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'IX_return_records_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_return_records_UpdatedById] ON [dbo].[return_records]([UpdatedById]);
IF OBJECT_ID(N'dbo.sale_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sale_lines') AND name = N'CreatedById')
    ALTER TABLE [dbo].[sale_lines] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.sale_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sale_lines') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[sale_lines] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.sale_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_sale_lines_createdBy_cashier')
    ALTER TABLE [dbo].[sale_lines] ADD CONSTRAINT [FK_sale_lines_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.sale_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_sale_lines_updatedBy_cashier')
    ALTER TABLE [dbo].[sale_lines] ADD CONSTRAINT [FK_sale_lines_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.sale_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.sale_lines') AND name = N'IX_sale_lines_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_sale_lines_CreatedById] ON [dbo].[sale_lines]([CreatedById]);
IF OBJECT_ID(N'dbo.sale_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.sale_lines') AND name = N'IX_sale_lines_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_sale_lines_UpdatedById] ON [dbo].[sale_lines]([UpdatedById]);
IF OBJECT_ID(N'dbo.sales', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'CreatedById')
    ALTER TABLE [dbo].[sales] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.sales', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[sales] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.sales', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_sales_createdBy_cashier')
    ALTER TABLE [dbo].[sales] ADD CONSTRAINT [FK_sales_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.sales', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_sales_updatedBy_cashier')
    ALTER TABLE [dbo].[sales] ADD CONSTRAINT [FK_sales_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.sales', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'IX_sales_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_sales_CreatedById] ON [dbo].[sales]([CreatedById]);
IF OBJECT_ID(N'dbo.sales', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'IX_sales_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_sales_UpdatedById] ON [dbo].[sales]([UpdatedById]);
IF OBJECT_ID(N'dbo.shift', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift') AND name = N'CreatedById')
    ALTER TABLE [dbo].[shift] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.shift', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[shift] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.shift', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_createdBy_cashier')
    ALTER TABLE [dbo].[shift] ADD CONSTRAINT [FK_shift_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.shift', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_updatedBy_cashier')
    ALTER TABLE [dbo].[shift] ADD CONSTRAINT [FK_shift_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.shift', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift') AND name = N'IX_shift_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_shift_CreatedById] ON [dbo].[shift]([CreatedById]);
IF OBJECT_ID(N'dbo.shift', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift') AND name = N'IX_shift_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_shift_UpdatedById] ON [dbo].[shift]([UpdatedById]);
IF OBJECT_ID(N'dbo.shift_cash_count_detail', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_count_detail') AND name = N'CreatedById')
    ALTER TABLE [dbo].[shift_cash_count_detail] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.shift_cash_count_detail', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_count_detail') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[shift_cash_count_detail] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.shift_cash_count_detail', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_cash_count_detail_createdBy_cashier')
    ALTER TABLE [dbo].[shift_cash_count_detail] ADD CONSTRAINT [FK_shift_cash_count_detail_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.shift_cash_count_detail', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_cash_count_detail_updatedBy_cashier')
    ALTER TABLE [dbo].[shift_cash_count_detail] ADD CONSTRAINT [FK_shift_cash_count_detail_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.shift_cash_count_detail', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift_cash_count_detail') AND name = N'IX_shift_cash_count_detail_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_shift_cash_count_detail_CreatedById] ON [dbo].[shift_cash_count_detail]([CreatedById]);
IF OBJECT_ID(N'dbo.shift_cash_count_detail', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift_cash_count_detail') AND name = N'IX_shift_cash_count_detail_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_shift_cash_count_detail_UpdatedById] ON [dbo].[shift_cash_count_detail]([UpdatedById]);
IF OBJECT_ID(N'dbo.shift_cash_movement', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_movement') AND name = N'CreatedById')
    ALTER TABLE [dbo].[shift_cash_movement] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.shift_cash_movement', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_movement') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[shift_cash_movement] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.shift_cash_movement', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_cash_movement_createdBy_cashier')
    ALTER TABLE [dbo].[shift_cash_movement] ADD CONSTRAINT [FK_shift_cash_movement_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.shift_cash_movement', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_cash_movement_updatedBy_cashier')
    ALTER TABLE [dbo].[shift_cash_movement] ADD CONSTRAINT [FK_shift_cash_movement_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.shift_cash_movement', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift_cash_movement') AND name = N'IX_shift_cash_movement_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_shift_cash_movement_CreatedById] ON [dbo].[shift_cash_movement]([CreatedById]);
IF OBJECT_ID(N'dbo.shift_cash_movement', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift_cash_movement') AND name = N'IX_shift_cash_movement_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_shift_cash_movement_UpdatedById] ON [dbo].[shift_cash_movement]([UpdatedById]);
IF OBJECT_ID(N'dbo.shift_closing_payment', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_closing_payment') AND name = N'CreatedById')
    ALTER TABLE [dbo].[shift_closing_payment] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.shift_closing_payment', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_closing_payment') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[shift_closing_payment] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.shift_closing_payment', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_closing_payment_createdBy_cashier')
    ALTER TABLE [dbo].[shift_closing_payment] ADD CONSTRAINT [FK_shift_closing_payment_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.shift_closing_payment', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_closing_payment_updatedBy_cashier')
    ALTER TABLE [dbo].[shift_closing_payment] ADD CONSTRAINT [FK_shift_closing_payment_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.shift_closing_payment', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift_closing_payment') AND name = N'IX_shift_closing_payment_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_shift_closing_payment_CreatedById] ON [dbo].[shift_closing_payment]([CreatedById]);
IF OBJECT_ID(N'dbo.shift_closing_payment', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift_closing_payment') AND name = N'IX_shift_closing_payment_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_shift_closing_payment_UpdatedById] ON [dbo].[shift_closing_payment]([UpdatedById]);
IF OBJECT_ID(N'dbo.stock_transfer_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND name = N'CreatedById')
    ALTER TABLE [dbo].[stock_transfer_lines] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.stock_transfer_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[stock_transfer_lines] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.stock_transfer_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_stock_transfer_lines_createdBy_cashier')
    ALTER TABLE [dbo].[stock_transfer_lines] ADD CONSTRAINT [FK_stock_transfer_lines_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.stock_transfer_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_stock_transfer_lines_updatedBy_cashier')
    ALTER TABLE [dbo].[stock_transfer_lines] ADD CONSTRAINT [FK_stock_transfer_lines_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.stock_transfer_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND name = N'IX_stock_transfer_lines_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_stock_transfer_lines_CreatedById] ON [dbo].[stock_transfer_lines]([CreatedById]);
IF OBJECT_ID(N'dbo.stock_transfer_lines', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND name = N'IX_stock_transfer_lines_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_stock_transfer_lines_UpdatedById] ON [dbo].[stock_transfer_lines]([UpdatedById]);
IF OBJECT_ID(N'dbo.stock_transfers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'CreatedById')
    ALTER TABLE [dbo].[stock_transfers] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.stock_transfers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[stock_transfers] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.stock_transfers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_stock_transfers_createdBy_cashier')
    ALTER TABLE [dbo].[stock_transfers] ADD CONSTRAINT [FK_stock_transfers_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.stock_transfers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_stock_transfers_updatedBy_cashier')
    ALTER TABLE [dbo].[stock_transfers] ADD CONSTRAINT [FK_stock_transfers_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.stock_transfers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'IX_stock_transfers_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_stock_transfers_CreatedById] ON [dbo].[stock_transfers]([CreatedById]);
IF OBJECT_ID(N'dbo.stock_transfers', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'IX_stock_transfers_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_stock_transfers_UpdatedById] ON [dbo].[stock_transfers]([UpdatedById]);
IF OBJECT_ID(N'dbo.UnitLegacyCodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND name = N'CreatedById')
    ALTER TABLE [dbo].[UnitLegacyCodes] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.UnitLegacyCodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[UnitLegacyCodes] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.UnitLegacyCodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_UnitLegacyCodes_createdBy_cashier')
    ALTER TABLE [dbo].[UnitLegacyCodes] ADD CONSTRAINT [FK_UnitLegacyCodes_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.UnitLegacyCodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_UnitLegacyCodes_updatedBy_cashier')
    ALTER TABLE [dbo].[UnitLegacyCodes] ADD CONSTRAINT [FK_UnitLegacyCodes_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.UnitLegacyCodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND name = N'IX_UnitLegacyCodes_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_UnitLegacyCodes_CreatedById] ON [dbo].[UnitLegacyCodes]([CreatedById]);
IF OBJECT_ID(N'dbo.UnitLegacyCodes', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND name = N'IX_UnitLegacyCodes_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_UnitLegacyCodes_UpdatedById] ON [dbo].[UnitLegacyCodes]([UpdatedById]);
IF OBJECT_ID(N'dbo.Units', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Units') AND name = N'CreatedById')
    ALTER TABLE [dbo].[Units] ADD [CreatedById] INT NULL;
IF OBJECT_ID(N'dbo.Units', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Units') AND name = N'UpdatedById')
    ALTER TABLE [dbo].[Units] ADD [UpdatedById] INT NULL;
IF OBJECT_ID(N'dbo.Units', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Units_createdBy_cashier')
    ALTER TABLE [dbo].[Units] ADD CONSTRAINT [FK_Units_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.Units', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Units_updatedBy_cashier')
    ALTER TABLE [dbo].[Units] ADD CONSTRAINT [FK_Units_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION;
IF OBJECT_ID(N'dbo.Units', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Units') AND name = N'IX_Units_CreatedById')
    CREATE NONCLUSTERED INDEX [IX_Units_CreatedById] ON [dbo].[Units]([CreatedById]);
IF OBJECT_ID(N'dbo.Units', N'U') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Units') AND name = N'IX_Units_UpdatedById')
    CREATE NONCLUSTERED INDEX [IX_Units_UpdatedById] ON [dbo].[Units]([UpdatedById]);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Units_createdBy_cashier') ALTER TABLE [dbo].[Units] DROP CONSTRAINT [FK_Units_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Units_updatedBy_cashier') ALTER TABLE [dbo].[Units] DROP CONSTRAINT [FK_Units_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Units') AND name = N'IX_Units_CreatedById') DROP INDEX [IX_Units_CreatedById] ON [dbo].[Units];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Units') AND name = N'IX_Units_UpdatedById') DROP INDEX [IX_Units_UpdatedById] ON [dbo].[Units];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Units') AND name = N'CreatedById') ALTER TABLE [dbo].[Units] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Units') AND name = N'UpdatedById') ALTER TABLE [dbo].[Units] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_UnitLegacyCodes_createdBy_cashier') ALTER TABLE [dbo].[UnitLegacyCodes] DROP CONSTRAINT [FK_UnitLegacyCodes_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_UnitLegacyCodes_updatedBy_cashier') ALTER TABLE [dbo].[UnitLegacyCodes] DROP CONSTRAINT [FK_UnitLegacyCodes_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND name = N'IX_UnitLegacyCodes_CreatedById') DROP INDEX [IX_UnitLegacyCodes_CreatedById] ON [dbo].[UnitLegacyCodes];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND name = N'IX_UnitLegacyCodes_UpdatedById') DROP INDEX [IX_UnitLegacyCodes_UpdatedById] ON [dbo].[UnitLegacyCodes];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND name = N'CreatedById') ALTER TABLE [dbo].[UnitLegacyCodes] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND name = N'UpdatedById') ALTER TABLE [dbo].[UnitLegacyCodes] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_stock_transfers_createdBy_cashier') ALTER TABLE [dbo].[stock_transfers] DROP CONSTRAINT [FK_stock_transfers_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_stock_transfers_updatedBy_cashier') ALTER TABLE [dbo].[stock_transfers] DROP CONSTRAINT [FK_stock_transfers_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'IX_stock_transfers_CreatedById') DROP INDEX [IX_stock_transfers_CreatedById] ON [dbo].[stock_transfers];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'IX_stock_transfers_UpdatedById') DROP INDEX [IX_stock_transfers_UpdatedById] ON [dbo].[stock_transfers];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'CreatedById') ALTER TABLE [dbo].[stock_transfers] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'UpdatedById') ALTER TABLE [dbo].[stock_transfers] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_stock_transfer_lines_createdBy_cashier') ALTER TABLE [dbo].[stock_transfer_lines] DROP CONSTRAINT [FK_stock_transfer_lines_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_stock_transfer_lines_updatedBy_cashier') ALTER TABLE [dbo].[stock_transfer_lines] DROP CONSTRAINT [FK_stock_transfer_lines_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND name = N'IX_stock_transfer_lines_CreatedById') DROP INDEX [IX_stock_transfer_lines_CreatedById] ON [dbo].[stock_transfer_lines];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND name = N'IX_stock_transfer_lines_UpdatedById') DROP INDEX [IX_stock_transfer_lines_UpdatedById] ON [dbo].[stock_transfer_lines];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND name = N'CreatedById') ALTER TABLE [dbo].[stock_transfer_lines] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND name = N'UpdatedById') ALTER TABLE [dbo].[stock_transfer_lines] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_closing_payment_createdBy_cashier') ALTER TABLE [dbo].[shift_closing_payment] DROP CONSTRAINT [FK_shift_closing_payment_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_closing_payment_updatedBy_cashier') ALTER TABLE [dbo].[shift_closing_payment] DROP CONSTRAINT [FK_shift_closing_payment_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift_closing_payment') AND name = N'IX_shift_closing_payment_CreatedById') DROP INDEX [IX_shift_closing_payment_CreatedById] ON [dbo].[shift_closing_payment];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift_closing_payment') AND name = N'IX_shift_closing_payment_UpdatedById') DROP INDEX [IX_shift_closing_payment_UpdatedById] ON [dbo].[shift_closing_payment];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_closing_payment') AND name = N'CreatedById') ALTER TABLE [dbo].[shift_closing_payment] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_closing_payment') AND name = N'UpdatedById') ALTER TABLE [dbo].[shift_closing_payment] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_cash_movement_createdBy_cashier') ALTER TABLE [dbo].[shift_cash_movement] DROP CONSTRAINT [FK_shift_cash_movement_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_cash_movement_updatedBy_cashier') ALTER TABLE [dbo].[shift_cash_movement] DROP CONSTRAINT [FK_shift_cash_movement_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift_cash_movement') AND name = N'IX_shift_cash_movement_CreatedById') DROP INDEX [IX_shift_cash_movement_CreatedById] ON [dbo].[shift_cash_movement];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift_cash_movement') AND name = N'IX_shift_cash_movement_UpdatedById') DROP INDEX [IX_shift_cash_movement_UpdatedById] ON [dbo].[shift_cash_movement];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_movement') AND name = N'CreatedById') ALTER TABLE [dbo].[shift_cash_movement] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_movement') AND name = N'UpdatedById') ALTER TABLE [dbo].[shift_cash_movement] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_cash_count_detail_createdBy_cashier') ALTER TABLE [dbo].[shift_cash_count_detail] DROP CONSTRAINT [FK_shift_cash_count_detail_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_cash_count_detail_updatedBy_cashier') ALTER TABLE [dbo].[shift_cash_count_detail] DROP CONSTRAINT [FK_shift_cash_count_detail_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift_cash_count_detail') AND name = N'IX_shift_cash_count_detail_CreatedById') DROP INDEX [IX_shift_cash_count_detail_CreatedById] ON [dbo].[shift_cash_count_detail];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift_cash_count_detail') AND name = N'IX_shift_cash_count_detail_UpdatedById') DROP INDEX [IX_shift_cash_count_detail_UpdatedById] ON [dbo].[shift_cash_count_detail];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_count_detail') AND name = N'CreatedById') ALTER TABLE [dbo].[shift_cash_count_detail] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift_cash_count_detail') AND name = N'UpdatedById') ALTER TABLE [dbo].[shift_cash_count_detail] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_createdBy_cashier') ALTER TABLE [dbo].[shift] DROP CONSTRAINT [FK_shift_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_shift_updatedBy_cashier') ALTER TABLE [dbo].[shift] DROP CONSTRAINT [FK_shift_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift') AND name = N'IX_shift_CreatedById') DROP INDEX [IX_shift_CreatedById] ON [dbo].[shift];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.shift') AND name = N'IX_shift_UpdatedById') DROP INDEX [IX_shift_UpdatedById] ON [dbo].[shift];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift') AND name = N'CreatedById') ALTER TABLE [dbo].[shift] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.shift') AND name = N'UpdatedById') ALTER TABLE [dbo].[shift] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_sales_createdBy_cashier') ALTER TABLE [dbo].[sales] DROP CONSTRAINT [FK_sales_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_sales_updatedBy_cashier') ALTER TABLE [dbo].[sales] DROP CONSTRAINT [FK_sales_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'IX_sales_CreatedById') DROP INDEX [IX_sales_CreatedById] ON [dbo].[sales];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'IX_sales_UpdatedById') DROP INDEX [IX_sales_UpdatedById] ON [dbo].[sales];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'CreatedById') ALTER TABLE [dbo].[sales] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'UpdatedById') ALTER TABLE [dbo].[sales] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_sale_lines_createdBy_cashier') ALTER TABLE [dbo].[sale_lines] DROP CONSTRAINT [FK_sale_lines_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_sale_lines_updatedBy_cashier') ALTER TABLE [dbo].[sale_lines] DROP CONSTRAINT [FK_sale_lines_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.sale_lines') AND name = N'IX_sale_lines_CreatedById') DROP INDEX [IX_sale_lines_CreatedById] ON [dbo].[sale_lines];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.sale_lines') AND name = N'IX_sale_lines_UpdatedById') DROP INDEX [IX_sale_lines_UpdatedById] ON [dbo].[sale_lines];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sale_lines') AND name = N'CreatedById') ALTER TABLE [dbo].[sale_lines] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.sale_lines') AND name = N'UpdatedById') ALTER TABLE [dbo].[sale_lines] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_return_records_createdBy_cashier') ALTER TABLE [dbo].[return_records] DROP CONSTRAINT [FK_return_records_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_return_records_updatedBy_cashier') ALTER TABLE [dbo].[return_records] DROP CONSTRAINT [FK_return_records_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'IX_return_records_CreatedById') DROP INDEX [IX_return_records_CreatedById] ON [dbo].[return_records];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'IX_return_records_UpdatedById') DROP INDEX [IX_return_records_UpdatedById] ON [dbo].[return_records];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'CreatedById') ALTER TABLE [dbo].[return_records] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'UpdatedById') ALTER TABLE [dbo].[return_records] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_return_lines_createdBy_cashier') ALTER TABLE [dbo].[return_lines] DROP CONSTRAINT [FK_return_lines_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_return_lines_updatedBy_cashier') ALTER TABLE [dbo].[return_lines] DROP CONSTRAINT [FK_return_lines_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.return_lines') AND name = N'IX_return_lines_CreatedById') DROP INDEX [IX_return_lines_CreatedById] ON [dbo].[return_lines];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.return_lines') AND name = N'IX_return_lines_UpdatedById') DROP INDEX [IX_return_lines_UpdatedById] ON [dbo].[return_lines];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_lines') AND name = N'CreatedById') ALTER TABLE [dbo].[return_lines] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.return_lines') AND name = N'UpdatedById') ALTER TABLE [dbo].[return_lines] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_replenishment_requests_createdBy_cashier') ALTER TABLE [dbo].[replenishment_requests] DROP CONSTRAINT [FK_replenishment_requests_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_replenishment_requests_updatedBy_cashier') ALTER TABLE [dbo].[replenishment_requests] DROP CONSTRAINT [FK_replenishment_requests_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.replenishment_requests') AND name = N'IX_replenishment_requests_CreatedById') DROP INDEX [IX_replenishment_requests_CreatedById] ON [dbo].[replenishment_requests];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.replenishment_requests') AND name = N'IX_replenishment_requests_UpdatedById') DROP INDEX [IX_replenishment_requests_UpdatedById] ON [dbo].[replenishment_requests];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_requests') AND name = N'CreatedById') ALTER TABLE [dbo].[replenishment_requests] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_requests') AND name = N'UpdatedById') ALTER TABLE [dbo].[replenishment_requests] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_replenishment_request_lines_createdBy_cashier') ALTER TABLE [dbo].[replenishment_request_lines] DROP CONSTRAINT [FK_replenishment_request_lines_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_replenishment_request_lines_updatedBy_cashier') ALTER TABLE [dbo].[replenishment_request_lines] DROP CONSTRAINT [FK_replenishment_request_lines_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.replenishment_request_lines') AND name = N'IX_replenishment_request_lines_CreatedById') DROP INDEX [IX_replenishment_request_lines_CreatedById] ON [dbo].[replenishment_request_lines];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.replenishment_request_lines') AND name = N'IX_replenishment_request_lines_UpdatedById') DROP INDEX [IX_replenishment_request_lines_UpdatedById] ON [dbo].[replenishment_request_lines];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_request_lines') AND name = N'CreatedById') ALTER TABLE [dbo].[replenishment_request_lines] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_request_lines') AND name = N'UpdatedById') ALTER TABLE [dbo].[replenishment_request_lines] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_replenishment_policies_createdBy_cashier') ALTER TABLE [dbo].[replenishment_policies] DROP CONSTRAINT [FK_replenishment_policies_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_replenishment_policies_updatedBy_cashier') ALTER TABLE [dbo].[replenishment_policies] DROP CONSTRAINT [FK_replenishment_policies_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.replenishment_policies') AND name = N'IX_replenishment_policies_CreatedById') DROP INDEX [IX_replenishment_policies_CreatedById] ON [dbo].[replenishment_policies];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.replenishment_policies') AND name = N'IX_replenishment_policies_UpdatedById') DROP INDEX [IX_replenishment_policies_UpdatedById] ON [dbo].[replenishment_policies];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_policies') AND name = N'CreatedById') ALTER TABLE [dbo].[replenishment_policies] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.replenishment_policies') AND name = N'UpdatedById') ALTER TABLE [dbo].[replenishment_policies] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_receiving_backup_events_createdBy_cashier') ALTER TABLE [dbo].[receiving_backup_events] DROP CONSTRAINT [FK_receiving_backup_events_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_receiving_backup_events_updatedBy_cashier') ALTER TABLE [dbo].[receiving_backup_events] DROP CONSTRAINT [FK_receiving_backup_events_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'IX_receiving_backup_events_CreatedById') DROP INDEX [IX_receiving_backup_events_CreatedById] ON [dbo].[receiving_backup_events];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'IX_receiving_backup_events_UpdatedById') DROP INDEX [IX_receiving_backup_events_UpdatedById] ON [dbo].[receiving_backup_events];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'CreatedById') ALTER TABLE [dbo].[receiving_backup_events] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'UpdatedById') ALTER TABLE [dbo].[receiving_backup_events] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_orders_createdBy_cashier') ALTER TABLE [dbo].[purchase_orders] DROP CONSTRAINT [FK_purchase_orders_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_orders_updatedBy_cashier') ALTER TABLE [dbo].[purchase_orders] DROP CONSTRAINT [FK_purchase_orders_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_orders') AND name = N'IX_purchase_orders_CreatedById') DROP INDEX [IX_purchase_orders_CreatedById] ON [dbo].[purchase_orders];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_orders') AND name = N'IX_purchase_orders_UpdatedById') DROP INDEX [IX_purchase_orders_UpdatedById] ON [dbo].[purchase_orders];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_orders') AND name = N'CreatedById') ALTER TABLE [dbo].[purchase_orders] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_orders') AND name = N'UpdatedById') ALTER TABLE [dbo].[purchase_orders] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_order_sources_createdBy_cashier') ALTER TABLE [dbo].[purchase_order_sources] DROP CONSTRAINT [FK_purchase_order_sources_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_order_sources_updatedBy_cashier') ALTER TABLE [dbo].[purchase_order_sources] DROP CONSTRAINT [FK_purchase_order_sources_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_order_sources') AND name = N'IX_purchase_order_sources_CreatedById') DROP INDEX [IX_purchase_order_sources_CreatedById] ON [dbo].[purchase_order_sources];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_order_sources') AND name = N'IX_purchase_order_sources_UpdatedById') DROP INDEX [IX_purchase_order_sources_UpdatedById] ON [dbo].[purchase_order_sources];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_sources') AND name = N'CreatedById') ALTER TABLE [dbo].[purchase_order_sources] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_sources') AND name = N'UpdatedById') ALTER TABLE [dbo].[purchase_order_sources] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_order_lines_createdBy_cashier') ALTER TABLE [dbo].[purchase_order_lines] DROP CONSTRAINT [FK_purchase_order_lines_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_order_lines_updatedBy_cashier') ALTER TABLE [dbo].[purchase_order_lines] DROP CONSTRAINT [FK_purchase_order_lines_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_order_lines') AND name = N'IX_purchase_order_lines_CreatedById') DROP INDEX [IX_purchase_order_lines_CreatedById] ON [dbo].[purchase_order_lines];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_order_lines') AND name = N'IX_purchase_order_lines_UpdatedById') DROP INDEX [IX_purchase_order_lines_UpdatedById] ON [dbo].[purchase_order_lines];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_lines') AND name = N'CreatedById') ALTER TABLE [dbo].[purchase_order_lines] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_order_lines') AND name = N'UpdatedById') ALTER TABLE [dbo].[purchase_order_lines] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_lines_createdBy_cashier') ALTER TABLE [dbo].[purchase_lines] DROP CONSTRAINT [FK_purchase_lines_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_lines_updatedBy_cashier') ALTER TABLE [dbo].[purchase_lines] DROP CONSTRAINT [FK_purchase_lines_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'IX_purchase_lines_CreatedById') DROP INDEX [IX_purchase_lines_CreatedById] ON [dbo].[purchase_lines];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'IX_purchase_lines_UpdatedById') DROP INDEX [IX_purchase_lines_UpdatedById] ON [dbo].[purchase_lines];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'CreatedById') ALTER TABLE [dbo].[purchase_lines] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'UpdatedById') ALTER TABLE [dbo].[purchase_lines] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_invoices_createdBy_cashier') ALTER TABLE [dbo].[purchase_invoices] DROP CONSTRAINT [FK_purchase_invoices_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_invoices_updatedBy_cashier') ALTER TABLE [dbo].[purchase_invoices] DROP CONSTRAINT [FK_purchase_invoices_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'IX_purchase_invoices_CreatedById') DROP INDEX [IX_purchase_invoices_CreatedById] ON [dbo].[purchase_invoices];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'IX_purchase_invoices_UpdatedById') DROP INDEX [IX_purchase_invoices_UpdatedById] ON [dbo].[purchase_invoices];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'CreatedById') ALTER TABLE [dbo].[purchase_invoices] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'UpdatedById') ALTER TABLE [dbo].[purchase_invoices] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_return_item_createdBy_cashier') ALTER TABLE [dbo].[pos_return_item] DROP CONSTRAINT [FK_pos_return_item_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_return_item_updatedBy_cashier') ALTER TABLE [dbo].[pos_return_item] DROP CONSTRAINT [FK_pos_return_item_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_return_item') AND name = N'IX_pos_return_item_CreatedById') DROP INDEX [IX_pos_return_item_CreatedById] ON [dbo].[pos_return_item];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_return_item') AND name = N'IX_pos_return_item_UpdatedById') DROP INDEX [IX_pos_return_item_UpdatedById] ON [dbo].[pos_return_item];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return_item') AND name = N'CreatedById') ALTER TABLE [dbo].[pos_return_item] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return_item') AND name = N'UpdatedById') ALTER TABLE [dbo].[pos_return_item] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_return_createdBy_cashier') ALTER TABLE [dbo].[pos_return] DROP CONSTRAINT [FK_pos_return_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_return_updatedBy_cashier') ALTER TABLE [dbo].[pos_return] DROP CONSTRAINT [FK_pos_return_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_return') AND name = N'IX_pos_return_CreatedById') DROP INDEX [IX_pos_return_CreatedById] ON [dbo].[pos_return];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_return') AND name = N'IX_pos_return_UpdatedById') DROP INDEX [IX_pos_return_UpdatedById] ON [dbo].[pos_return];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return') AND name = N'CreatedById') ALTER TABLE [dbo].[pos_return] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_return') AND name = N'UpdatedById') ALTER TABLE [dbo].[pos_return] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_payment_createdBy_cashier') ALTER TABLE [dbo].[pos_payment] DROP CONSTRAINT [FK_pos_payment_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_payment_updatedBy_cashier') ALTER TABLE [dbo].[pos_payment] DROP CONSTRAINT [FK_pos_payment_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_payment') AND name = N'IX_pos_payment_CreatedById') DROP INDEX [IX_pos_payment_CreatedById] ON [dbo].[pos_payment];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_payment') AND name = N'IX_pos_payment_UpdatedById') DROP INDEX [IX_pos_payment_UpdatedById] ON [dbo].[pos_payment];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_payment') AND name = N'CreatedById') ALTER TABLE [dbo].[pos_payment] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_payment') AND name = N'UpdatedById') ALTER TABLE [dbo].[pos_payment] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_item_createdBy_cashier') ALTER TABLE [dbo].[pos_item] DROP CONSTRAINT [FK_pos_item_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_item_updatedBy_cashier') ALTER TABLE [dbo].[pos_item] DROP CONSTRAINT [FK_pos_item_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_item') AND name = N'IX_pos_item_CreatedById') DROP INDEX [IX_pos_item_CreatedById] ON [dbo].[pos_item];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos_item') AND name = N'IX_pos_item_UpdatedById') DROP INDEX [IX_pos_item_UpdatedById] ON [dbo].[pos_item];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_item') AND name = N'CreatedById') ALTER TABLE [dbo].[pos_item] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos_item') AND name = N'UpdatedById') ALTER TABLE [dbo].[pos_item] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_createdBy_cashier') ALTER TABLE [dbo].[pos] DROP CONSTRAINT [FK_pos_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_pos_updatedBy_cashier') ALTER TABLE [dbo].[pos] DROP CONSTRAINT [FK_pos_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos') AND name = N'IX_pos_CreatedById') DROP INDEX [IX_pos_CreatedById] ON [dbo].[pos];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.pos') AND name = N'IX_pos_UpdatedById') DROP INDEX [IX_pos_UpdatedById] ON [dbo].[pos];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos') AND name = N'CreatedById') ALTER TABLE [dbo].[pos] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.pos') AND name = N'UpdatedById') ALTER TABLE [dbo].[pos] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_payments_createdBy_cashier') ALTER TABLE [dbo].[payments] DROP CONSTRAINT [FK_payments_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_payments_updatedBy_cashier') ALTER TABLE [dbo].[payments] DROP CONSTRAINT [FK_payments_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.payments') AND name = N'IX_payments_CreatedById') DROP INDEX [IX_payments_CreatedById] ON [dbo].[payments];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.payments') AND name = N'IX_payments_UpdatedById') DROP INDEX [IX_payments_UpdatedById] ON [dbo].[payments];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.payments') AND name = N'CreatedById') ALTER TABLE [dbo].[payments] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.payments') AND name = N'UpdatedById') ALTER TABLE [dbo].[payments] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_offers_createdBy_cashier') ALTER TABLE [dbo].[offers] DROP CONSTRAINT [FK_offers_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_offers_updatedBy_cashier') ALTER TABLE [dbo].[offers] DROP CONSTRAINT [FK_offers_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.offers') AND name = N'IX_offers_CreatedById') DROP INDEX [IX_offers_CreatedById] ON [dbo].[offers];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.offers') AND name = N'IX_offers_UpdatedById') DROP INDEX [IX_offers_UpdatedById] ON [dbo].[offers];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.offers') AND name = N'CreatedById') ALTER TABLE [dbo].[offers] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.offers') AND name = N'UpdatedById') ALTER TABLE [dbo].[offers] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_notification_deliveries_createdBy_cashier') ALTER TABLE [dbo].[notification_deliveries] DROP CONSTRAINT [FK_notification_deliveries_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_notification_deliveries_updatedBy_cashier') ALTER TABLE [dbo].[notification_deliveries] DROP CONSTRAINT [FK_notification_deliveries_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.notification_deliveries') AND name = N'IX_notification_deliveries_CreatedById') DROP INDEX [IX_notification_deliveries_CreatedById] ON [dbo].[notification_deliveries];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.notification_deliveries') AND name = N'IX_notification_deliveries_UpdatedById') DROP INDEX [IX_notification_deliveries_UpdatedById] ON [dbo].[notification_deliveries];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.notification_deliveries') AND name = N'CreatedById') ALTER TABLE [dbo].[notification_deliveries] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.notification_deliveries') AND name = N'UpdatedById') ALTER TABLE [dbo].[notification_deliveries] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Manufacturers_createdBy_cashier') ALTER TABLE [dbo].[Manufacturers] DROP CONSTRAINT [FK_Manufacturers_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Manufacturers_updatedBy_cashier') ALTER TABLE [dbo].[Manufacturers] DROP CONSTRAINT [FK_Manufacturers_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Manufacturers') AND name = N'IX_Manufacturers_CreatedById') DROP INDEX [IX_Manufacturers_CreatedById] ON [dbo].[Manufacturers];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Manufacturers') AND name = N'IX_Manufacturers_UpdatedById') DROP INDEX [IX_Manufacturers_UpdatedById] ON [dbo].[Manufacturers];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Manufacturers') AND name = N'CreatedById') ALTER TABLE [dbo].[Manufacturers] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Manufacturers') AND name = N'UpdatedById') ALTER TABLE [dbo].[Manufacturers] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ManufacturerLegacyCodes_createdBy_cashier') ALTER TABLE [dbo].[ManufacturerLegacyCodes] DROP CONSTRAINT [FK_ManufacturerLegacyCodes_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ManufacturerLegacyCodes_updatedBy_cashier') ALTER TABLE [dbo].[ManufacturerLegacyCodes] DROP CONSTRAINT [FK_ManufacturerLegacyCodes_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND name = N'IX_ManufacturerLegacyCodes_CreatedById') DROP INDEX [IX_ManufacturerLegacyCodes_CreatedById] ON [dbo].[ManufacturerLegacyCodes];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND name = N'IX_ManufacturerLegacyCodes_UpdatedById') DROP INDEX [IX_ManufacturerLegacyCodes_UpdatedById] ON [dbo].[ManufacturerLegacyCodes];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND name = N'CreatedById') ALTER TABLE [dbo].[ManufacturerLegacyCodes] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND name = N'UpdatedById') ALTER TABLE [dbo].[ManufacturerLegacyCodes] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Locations_createdBy_cashier') ALTER TABLE [dbo].[Locations] DROP CONSTRAINT [FK_Locations_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Locations_updatedBy_cashier') ALTER TABLE [dbo].[Locations] DROP CONSTRAINT [FK_Locations_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Locations') AND name = N'IX_Locations_CreatedById') DROP INDEX [IX_Locations_CreatedById] ON [dbo].[Locations];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Locations') AND name = N'IX_Locations_UpdatedById') DROP INDEX [IX_Locations_UpdatedById] ON [dbo].[Locations];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Locations') AND name = N'CreatedById') ALTER TABLE [dbo].[Locations] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Locations') AND name = N'UpdatedById') ALTER TABLE [dbo].[Locations] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_items_createdBy_cashier') ALTER TABLE [dbo].[items] DROP CONSTRAINT [FK_items_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_items_updatedBy_cashier') ALTER TABLE [dbo].[items] DROP CONSTRAINT [FK_items_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'IX_items_CreatedById') DROP INDEX [IX_items_CreatedById] ON [dbo].[items];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'IX_items_UpdatedById') DROP INDEX [IX_items_UpdatedById] ON [dbo].[items];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'CreatedById') ALTER TABLE [dbo].[items] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'UpdatedById') ALTER TABLE [dbo].[items] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ItemBarcodes_createdBy_cashier') ALTER TABLE [dbo].[ItemBarcodes] DROP CONSTRAINT [FK_ItemBarcodes_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ItemBarcodes_updatedBy_cashier') ALTER TABLE [dbo].[ItemBarcodes] DROP CONSTRAINT [FK_ItemBarcodes_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND name = N'IX_ItemBarcodes_CreatedById') DROP INDEX [IX_ItemBarcodes_CreatedById] ON [dbo].[ItemBarcodes];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND name = N'IX_ItemBarcodes_UpdatedById') DROP INDEX [IX_ItemBarcodes_UpdatedById] ON [dbo].[ItemBarcodes];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND name = N'CreatedById') ALTER TABLE [dbo].[ItemBarcodes] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND name = N'UpdatedById') ALTER TABLE [dbo].[ItemBarcodes] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_item_daily_sales_createdBy_cashier') ALTER TABLE [dbo].[item_daily_sales] DROP CONSTRAINT [FK_item_daily_sales_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_item_daily_sales_updatedBy_cashier') ALTER TABLE [dbo].[item_daily_sales] DROP CONSTRAINT [FK_item_daily_sales_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.item_daily_sales') AND name = N'IX_item_daily_sales_CreatedById') DROP INDEX [IX_item_daily_sales_CreatedById] ON [dbo].[item_daily_sales];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.item_daily_sales') AND name = N'IX_item_daily_sales_UpdatedById') DROP INDEX [IX_item_daily_sales_UpdatedById] ON [dbo].[item_daily_sales];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.item_daily_sales') AND name = N'CreatedById') ALTER TABLE [dbo].[item_daily_sales] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.item_daily_sales') AND name = N'UpdatedById') ALTER TABLE [dbo].[item_daily_sales] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_document_counters_createdBy_cashier') ALTER TABLE [dbo].[document_counters] DROP CONSTRAINT [FK_document_counters_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_document_counters_updatedBy_cashier') ALTER TABLE [dbo].[document_counters] DROP CONSTRAINT [FK_document_counters_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.document_counters') AND name = N'IX_document_counters_CreatedById') DROP INDEX [IX_document_counters_CreatedById] ON [dbo].[document_counters];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.document_counters') AND name = N'IX_document_counters_UpdatedById') DROP INDEX [IX_document_counters_UpdatedById] ON [dbo].[document_counters];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.document_counters') AND name = N'CreatedById') ALTER TABLE [dbo].[document_counters] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.document_counters') AND name = N'UpdatedById') ALTER TABLE [dbo].[document_counters] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_settings_createdBy_cashier') ALTER TABLE [dbo].[delivery_settings] DROP CONSTRAINT [FK_delivery_settings_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_settings_updatedBy_cashier') ALTER TABLE [dbo].[delivery_settings] DROP CONSTRAINT [FK_delivery_settings_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_settings') AND name = N'IX_delivery_settings_CreatedById') DROP INDEX [IX_delivery_settings_CreatedById] ON [dbo].[delivery_settings];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_settings') AND name = N'IX_delivery_settings_UpdatedById') DROP INDEX [IX_delivery_settings_UpdatedById] ON [dbo].[delivery_settings];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_settings') AND name = N'CreatedById') ALTER TABLE [dbo].[delivery_settings] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_settings') AND name = N'UpdatedById') ALTER TABLE [dbo].[delivery_settings] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_orders_createdBy_cashier') ALTER TABLE [dbo].[delivery_orders] DROP CONSTRAINT [FK_delivery_orders_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_orders_updatedBy_cashier') ALTER TABLE [dbo].[delivery_orders] DROP CONSTRAINT [FK_delivery_orders_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'IX_delivery_orders_CreatedById') DROP INDEX [IX_delivery_orders_CreatedById] ON [dbo].[delivery_orders];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'IX_delivery_orders_UpdatedById') DROP INDEX [IX_delivery_orders_UpdatedById] ON [dbo].[delivery_orders];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'CreatedById') ALTER TABLE [dbo].[delivery_orders] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'UpdatedById') ALTER TABLE [dbo].[delivery_orders] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_order_lines_createdBy_cashier') ALTER TABLE [dbo].[delivery_order_lines] DROP CONSTRAINT [FK_delivery_order_lines_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_order_lines_updatedBy_cashier') ALTER TABLE [dbo].[delivery_order_lines] DROP CONSTRAINT [FK_delivery_order_lines_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND name = N'IX_delivery_order_lines_CreatedById') DROP INDEX [IX_delivery_order_lines_CreatedById] ON [dbo].[delivery_order_lines];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND name = N'IX_delivery_order_lines_UpdatedById') DROP INDEX [IX_delivery_order_lines_UpdatedById] ON [dbo].[delivery_order_lines];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND name = N'CreatedById') ALTER TABLE [dbo].[delivery_order_lines] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND name = N'UpdatedById') ALTER TABLE [dbo].[delivery_order_lines] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CustVendor_createdBy_cashier') ALTER TABLE [dbo].[CustVendor] DROP CONSTRAINT [FK_CustVendor_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CustVendor_updatedBy_cashier') ALTER TABLE [dbo].[CustVendor] DROP CONSTRAINT [FK_CustVendor_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CustVendor') AND name = N'IX_CustVendor_CreatedById') DROP INDEX [IX_CustVendor_CreatedById] ON [dbo].[CustVendor];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CustVendor') AND name = N'IX_CustVendor_UpdatedById') DROP INDEX [IX_CustVendor_UpdatedById] ON [dbo].[CustVendor];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CustVendor') AND name = N'CreatedById') ALTER TABLE [dbo].[CustVendor] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CustVendor') AND name = N'UpdatedById') ALTER TABLE [dbo].[CustVendor] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_couriers_createdBy_cashier') ALTER TABLE [dbo].[couriers] DROP CONSTRAINT [FK_couriers_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_couriers_updatedBy_cashier') ALTER TABLE [dbo].[couriers] DROP CONSTRAINT [FK_couriers_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.couriers') AND name = N'IX_couriers_CreatedById') DROP INDEX [IX_couriers_CreatedById] ON [dbo].[couriers];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.couriers') AND name = N'IX_couriers_UpdatedById') DROP INDEX [IX_couriers_UpdatedById] ON [dbo].[couriers];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.couriers') AND name = N'CreatedById') ALTER TABLE [dbo].[couriers] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.couriers') AND name = N'UpdatedById') ALTER TABLE [dbo].[couriers] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_commission_item_createdBy_cashier') ALTER TABLE [dbo].[commission_item] DROP CONSTRAINT [FK_commission_item_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_commission_item_updatedBy_cashier') ALTER TABLE [dbo].[commission_item] DROP CONSTRAINT [FK_commission_item_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.commission_item') AND name = N'IX_commission_item_CreatedById') DROP INDEX [IX_commission_item_CreatedById] ON [dbo].[commission_item];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.commission_item') AND name = N'IX_commission_item_UpdatedById') DROP INDEX [IX_commission_item_UpdatedById] ON [dbo].[commission_item];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.commission_item') AND name = N'CreatedById') ALTER TABLE [dbo].[commission_item] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.commission_item') AND name = N'UpdatedById') ALTER TABLE [dbo].[commission_item] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Categories_createdBy_cashier') ALTER TABLE [dbo].[Categories] DROP CONSTRAINT [FK_Categories_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Categories_updatedBy_cashier') ALTER TABLE [dbo].[Categories] DROP CONSTRAINT [FK_Categories_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Categories') AND name = N'IX_Categories_CreatedById') DROP INDEX [IX_Categories_CreatedById] ON [dbo].[Categories];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Categories') AND name = N'IX_Categories_UpdatedById') DROP INDEX [IX_Categories_UpdatedById] ON [dbo].[Categories];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Categories') AND name = N'CreatedById') ALTER TABLE [dbo].[Categories] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Categories') AND name = N'UpdatedById') ALTER TABLE [dbo].[Categories] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CatalogueVersion_createdBy_cashier') ALTER TABLE [dbo].[CatalogueVersion] DROP CONSTRAINT [FK_CatalogueVersion_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_CatalogueVersion_updatedBy_cashier') ALTER TABLE [dbo].[CatalogueVersion] DROP CONSTRAINT [FK_CatalogueVersion_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CatalogueVersion') AND name = N'IX_CatalogueVersion_CreatedById') DROP INDEX [IX_CatalogueVersion_CreatedById] ON [dbo].[CatalogueVersion];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.CatalogueVersion') AND name = N'IX_CatalogueVersion_UpdatedById') DROP INDEX [IX_CatalogueVersion_UpdatedById] ON [dbo].[CatalogueVersion];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CatalogueVersion') AND name = N'CreatedById') ALTER TABLE [dbo].[CatalogueVersion] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.CatalogueVersion') AND name = N'UpdatedById') ALTER TABLE [dbo].[CatalogueVersion] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_cashier_createdBy_cashier') ALTER TABLE [dbo].[cashier] DROP CONSTRAINT [FK_cashier_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_cashier_updatedBy_cashier') ALTER TABLE [dbo].[cashier] DROP CONSTRAINT [FK_cashier_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'IX_cashier_CreatedById') DROP INDEX [IX_cashier_CreatedById] ON [dbo].[cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'IX_cashier_UpdatedById') DROP INDEX [IX_cashier_UpdatedById] ON [dbo].[cashier];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'CreatedById') ALTER TABLE [dbo].[cashier] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'UpdatedById') ALTER TABLE [dbo].[cashier] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_cash_session_createdBy_cashier') ALTER TABLE [dbo].[cash_session] DROP CONSTRAINT [FK_cash_session_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_cash_session_updatedBy_cashier') ALTER TABLE [dbo].[cash_session] DROP CONSTRAINT [FK_cash_session_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.cash_session') AND name = N'IX_cash_session_CreatedById') DROP INDEX [IX_cash_session_CreatedById] ON [dbo].[cash_session];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.cash_session') AND name = N'IX_cash_session_UpdatedById') DROP INDEX [IX_cash_session_UpdatedById] ON [dbo].[cash_session];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cash_session') AND name = N'CreatedById') ALTER TABLE [dbo].[cash_session] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cash_session') AND name = N'UpdatedById') ALTER TABLE [dbo].[cash_session] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_BrandMaster_createdBy_cashier') ALTER TABLE [dbo].[BrandMaster] DROP CONSTRAINT [FK_BrandMaster_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_BrandMaster_updatedBy_cashier') ALTER TABLE [dbo].[BrandMaster] DROP CONSTRAINT [FK_BrandMaster_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BrandMaster') AND name = N'IX_BrandMaster_CreatedById') DROP INDEX [IX_BrandMaster_CreatedById] ON [dbo].[BrandMaster];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BrandMaster') AND name = N'IX_BrandMaster_UpdatedById') DROP INDEX [IX_BrandMaster_UpdatedById] ON [dbo].[BrandMaster];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BrandMaster') AND name = N'CreatedById') ALTER TABLE [dbo].[BrandMaster] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.BrandMaster') AND name = N'UpdatedById') ALTER TABLE [dbo].[BrandMaster] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_branches_createdBy_cashier') ALTER TABLE [dbo].[branches] DROP CONSTRAINT [FK_branches_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_branches_updatedBy_cashier') ALTER TABLE [dbo].[branches] DROP CONSTRAINT [FK_branches_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'IX_branches_CreatedById') DROP INDEX [IX_branches_CreatedById] ON [dbo].[branches];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'IX_branches_UpdatedById') DROP INDEX [IX_branches_UpdatedById] ON [dbo].[branches];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'CreatedById') ALTER TABLE [dbo].[branches] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'UpdatedById') ALTER TABLE [dbo].[branches] DROP COLUMN [UpdatedById];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_batches_createdBy_cashier') ALTER TABLE [dbo].[batches] DROP CONSTRAINT [FK_batches_createdBy_cashier];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_batches_updatedBy_cashier') ALTER TABLE [dbo].[batches] DROP CONSTRAINT [FK_batches_updatedBy_cashier];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'IX_batches_CreatedById') DROP INDEX [IX_batches_CreatedById] ON [dbo].[batches];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'IX_batches_UpdatedById') DROP INDEX [IX_batches_UpdatedById] ON [dbo].[batches];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'CreatedById') ALTER TABLE [dbo].[batches] DROP COLUMN [CreatedById];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'UpdatedById') ALTER TABLE [dbo].[batches] DROP COLUMN [UpdatedById];
");
        }
    }
}
