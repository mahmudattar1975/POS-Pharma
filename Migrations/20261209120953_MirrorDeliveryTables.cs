using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dotnetpos.Migrations
{
    /// <inheritdoc />
    public partial class MirrorDeliveryTables : Migration
    {
        // Guarded baseline for the delivery ledger (delivery_settings, couriers,
        // delivery_orders, delivery_order_lines + delivery_order_no_seq) generated from
        // the live dbo schema. Applying this on the shared database is a no-op; on a
        // fresh database it recreates the objects exactly as they exist.
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.sequences WHERE [name] = N'delivery_order_no_seq' AND [schema_id] = SCHEMA_ID(N'dbo'))
    CREATE SEQUENCE [dbo].[delivery_order_no_seq] AS INT START WITH 1 INCREMENT BY 1;
IF OBJECT_ID(N'dbo.delivery_settings', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[delivery_settings] (
        [companyId] nvarchar(100) NOT NULL,
        [branchId] nvarchar(100) NOT NULL,
        [enabled] bit NOT NULL DEFAULT ((0)),
        [defaultCourierKind] nvarchar(20) NOT NULL DEFAULT (N'employee'),
        [feeMode] nvarchar(20) NOT NULL DEFAULT (N'flat'),
        [baseFee] decimal(12,3) NOT NULL DEFAULT ((0)),
        [perKmRate] decimal(12,3) NOT NULL DEFAULT ((0)),
        [maxFee] decimal(12,3) NULL,
        [freeAboveAmount] decimal(12,3) NULL,
        [codEnabled] bit NOT NULL DEFAULT ((1)),
        [prepaidEnabled] bit NOT NULL DEFAULT ((0)),
        [updatedAt] datetime2 NOT NULL,
        CONSTRAINT [delivery_settings_pkey] PRIMARY KEY CLUSTERED ([companyId] ASC, [branchId] ASC)
    );
END
IF OBJECT_ID(N'dbo.couriers', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[couriers] (
        [id] nvarchar(100) NOT NULL,
        [companyId] nvarchar(100) NOT NULL,
        [branchId] nvarchar(100) NOT NULL,
        [name] nvarchar(100) NOT NULL,
        [phone] nvarchar(50) NOT NULL,
        [kind] nvarchar(20) NOT NULL,
        [vehicle] nvarchar(100) NULL,
        [isActive] bit NOT NULL DEFAULT ((1)),
        [createdAt] datetime2 NOT NULL DEFAULT (sysdatetime()),
        [updatedAt] datetime2 NOT NULL DEFAULT (sysdatetime()),
        CONSTRAINT [couriers_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF OBJECT_ID(N'dbo.delivery_orders', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[delivery_orders] (
        [id] nvarchar(100) NOT NULL,
        [orderNo] nvarchar(50) NOT NULL,
        [companyId] nvarchar(100) NOT NULL DEFAULT (N'cc-co-001'),
        [branchId] nvarchar(100) NOT NULL,
        [source] nvarchar(20) NOT NULL,
        [platformName] nvarchar(100) NULL,
        [platformOrderNo] nvarchar(100) NULL,
        [platformCommission] decimal(12,3) NULL,
        [customerName] nvarchar(100) NOT NULL,
        [customerPhone] nvarchar(50) NOT NULL,
        [customerAddress] nvarchar(500) NULL,
        [notes] nvarchar(1000) NULL,
        [status] nvarchar(30) NOT NULL DEFAULT (N'new'),
        [paymentMode] nvarchar(20) NOT NULL DEFAULT (N'cod'),
        [paymentStatus] nvarchar(20) NOT NULL DEFAULT (N'unpaid'),
        [distanceKm] decimal(10,3) NULL,
        [subtotalExclVat] decimal(12,3) NOT NULL,
        [vatAmount] decimal(12,3) NOT NULL,
        [deliveryFee] decimal(12,3) NOT NULL,
        [totalInclVat] decimal(12,3) NOT NULL,
        [courierId] nvarchar(100) NULL,
        [saleId] nvarchar(100) NULL,
        [wasfatyRefNo] nvarchar(100) NULL,
        [requestedBy] nvarchar(100) NULL,
        [requestedAt] datetime2 NOT NULL DEFAULT (sysdatetime()),
        [createdAt] datetime2 NOT NULL DEFAULT (sysdatetime()),
        [updatedAt] datetime2 NOT NULL DEFAULT (sysdatetime()),
        CONSTRAINT [delivery_orders_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF OBJECT_ID(N'dbo.delivery_order_lines', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[delivery_order_lines] (
        [id] nvarchar(100) NOT NULL DEFAULT (newid()),
        [orderId] nvarchar(100) NOT NULL,
        [lineNo] int NOT NULL,
        [itemId] nvarchar(100) NOT NULL,
        [itemRowId] decimal(8,0) NOT NULL,
        [itemNameEn] nvarchar(100) NOT NULL,
        [itemNameAr] nvarchar(200) NOT NULL,
        [qty] int NOT NULL,
        [unitPrice] decimal(12,3) NOT NULL,
        [vatRate] decimal(6,4) NOT NULL,
        [batchNo] nvarchar(50) NULL,
        CONSTRAINT [delivery_order_lines_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_settings_branch_company')
    ALTER TABLE [dbo].[delivery_settings] ADD CONSTRAINT [FK_delivery_settings_branch_company] FOREIGN KEY ([companyId], [branchId]) REFERENCES [dbo].[branches] ([companyId], [id]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_couriers_branch_company')
    ALTER TABLE [dbo].[couriers] ADD CONSTRAINT [FK_couriers_branch_company] FOREIGN KEY ([companyId], [branchId]) REFERENCES [dbo].[branches] ([companyId], [id]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_orders_branch_company')
    ALTER TABLE [dbo].[delivery_orders] ADD CONSTRAINT [FK_delivery_orders_branch_company] FOREIGN KEY ([companyId], [branchId]) REFERENCES [dbo].[branches] ([companyId], [id]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_orders_courier_company_branch')
    ALTER TABLE [dbo].[delivery_orders] ADD CONSTRAINT [FK_delivery_orders_courier_company_branch] FOREIGN KEY ([companyId], [branchId], [courierId]) REFERENCES [dbo].[couriers] ([companyId], [branchId], [id]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_delivery_order_lines_order')
    ALTER TABLE [dbo].[delivery_order_lines] ADD CONSTRAINT [FK_delivery_order_lines_order] FOREIGN KEY ([orderId]) REFERENCES [dbo].[delivery_orders] ([id]) ON DELETE CASCADE;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.couriers') AND name = N'couriers_companyId_branchId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.couriers') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'companyId,branchId')
    CREATE INDEX [couriers_companyId_branchId_idx] ON [dbo].[couriers] ([companyId], [branchId]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.couriers') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'companyId,branchId,id' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [UX_couriers_company_branch_id] ON [dbo].[couriers] ([companyId], [branchId], [id]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'delivery_orders_branchId_status_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.delivery_orders') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'branchId,status')
    CREATE INDEX [delivery_orders_branchId_status_idx] ON [dbo].[delivery_orders] ([branchId], [status]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'delivery_orders_companyId_branchId_status_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.delivery_orders') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'companyId,branchId,status')
    CREATE INDEX [delivery_orders_companyId_branchId_status_idx] ON [dbo].[delivery_orders] ([companyId], [branchId], [status]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_orders') AND name = N'delivery_orders_companyId_status_requestedAt_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.delivery_orders') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'companyId,status,requestedAt')
    CREATE INDEX [delivery_orders_companyId_status_requestedAt_idx] ON [dbo].[delivery_orders] ([companyId], [status], [requestedAt]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.delivery_orders') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'orderNo' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [delivery_orders_orderNo_key] ON [dbo].[delivery_orders] ([orderNo]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND name = N'delivery_order_lines_orderId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'orderId')
    CREATE INDEX [delivery_order_lines_orderId_idx] ON [dbo].[delivery_order_lines] ([orderId]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.delivery_order_lines') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'orderId,lineNo' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [delivery_order_lines_orderId_lineNo_key] ON [dbo].[delivery_order_lines] ([orderId], [lineNo]);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.delivery_order_lines', N'U') IS NOT NULL DROP TABLE [dbo].[delivery_order_lines];
IF OBJECT_ID(N'dbo.delivery_orders', N'U') IS NOT NULL DROP TABLE [dbo].[delivery_orders];
IF OBJECT_ID(N'dbo.couriers', N'U') IS NOT NULL DROP TABLE [dbo].[couriers];
IF OBJECT_ID(N'dbo.delivery_settings', N'U') IS NOT NULL DROP TABLE [dbo].[delivery_settings];
IF EXISTS (SELECT 1 FROM sys.sequences WHERE [name] = N'delivery_order_no_seq' AND [schema_id] = SCHEMA_ID(N'dbo')) DROP SEQUENCE [dbo].[delivery_order_no_seq];
");
        }
    }
}
