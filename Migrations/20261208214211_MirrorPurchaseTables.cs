using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dotnetpos.Migrations
{
    /// <inheritdoc />
    public partial class MirrorPurchaseTables : Migration
    {
        // Guarded baseline for the purchasing mirror tables (document_counters,
        // purchase_invoices, purchase_lines) generated from the live dbo schema.
        // Applying this on the shared database is a no-op; on a fresh database it
        // recreates the tables, keys, foreign keys and indexes exactly as they exist.
        // Purchase returns are rows in purchase_invoices (isReturn + originalInvoiceNo),
        // not a separate table.
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.document_counters', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[document_counters] (
        [companyId] nvarchar(100) NOT NULL,
        [branchId] nvarchar(100) NOT NULL,
        [docKind] nvarchar(50) NOT NULL,
        [nextValue] int NOT NULL,
        [updatedAt] datetime2 NOT NULL DEFAULT (sysdatetime()),
        CONSTRAINT [document_counters_pkey] PRIMARY KEY CLUSTERED ([companyId] ASC, [branchId] ASC, [docKind] ASC)
    );
END
IF OBJECT_ID(N'dbo.purchase_invoices', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[purchase_invoices] (
        [id] nvarchar(100) NOT NULL,
        [invoiceNo] nvarchar(50) NOT NULL,
        [branchId] nvarchar(100) NOT NULL,
        [companyId] nvarchar(100) NOT NULL DEFAULT (N'cc-co-001'),
        [vendorId] nvarchar(100) NULL,
        [vendorNo] nvarchar(50) NULL,
        [vendorNameEn] nvarchar(100) NOT NULL,
        [vendorNameAr] nvarchar(200) NOT NULL,
        [vendorInvoiceNo] nvarchar(100) NOT NULL,
        [partyType] int NULL,
        [isReturn] bit NOT NULL DEFAULT ((0)),
        [originalInvoiceNo] nvarchar(100) NULL,
        [date] datetime2 NOT NULL,
        [receivedAt] datetime2 NULL,
        [receivedBy] nvarchar(100) NULL,
        [costCenterId] nvarchar(100) NULL,
        [notes] nvarchar(1000) NULL,
        [subtotalExclVat] decimal(12,3) NOT NULL,
        [totalDiscount] decimal(12,3) NOT NULL,
        [totalBonusValue] decimal(12,3) NOT NULL,
        [netExclVat] decimal(12,3) NOT NULL,
        [totalVatAmount] decimal(12,3) NOT NULL,
        [totalInclVat] decimal(12,3) NOT NULL,
        [createdAt] datetime2 NOT NULL DEFAULT (sysdatetime()),
        [updatedAt] datetime2 NOT NULL DEFAULT (sysdatetime()),
        CONSTRAINT [purchase_invoices_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF OBJECT_ID(N'dbo.purchase_lines', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[purchase_lines] (
        [id] nvarchar(100) NOT NULL DEFAULT (newid()),
        [lineIdText] nvarchar(100) NOT NULL,
        [purchaseInvoiceId] nvarchar(100) NOT NULL,
        [itemId] decimal(8,0) NOT NULL,
        [itemIdText] nvarchar(100) NOT NULL,
        [itemNameEn] nvarchar(100) NOT NULL,
        [itemNameAr] nvarchar(200) NOT NULL,
        [batchNo] nvarchar(50) NULL,
        [expiryDate] datetime2 NULL,
        [qty] int NOT NULL,
        [bonusQty] int NOT NULL DEFAULT ((0)),
        [totalQty] int NOT NULL,
        [unitPurchasePrice] decimal(12,3) NOT NULL,
        [purchaseDiscountPercent] decimal(6,4) NOT NULL,
        [unitCostPrice] decimal(12,3) NOT NULL,
        [netExclVat] decimal(12,3) NOT NULL,
        [vatAmount] decimal(12,3) NOT NULL,
        [totalInclVat] decimal(12,3) NOT NULL,
        CONSTRAINT [purchase_lines_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_invoices_branch_company')
    ALTER TABLE [dbo].[purchase_invoices] ADD CONSTRAINT [FK_purchase_invoices_branch_company] FOREIGN KEY ([companyId], [branchId]) REFERENCES [dbo].[branches] ([companyId], [id]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_purchase_lines_invoice')
    ALTER TABLE [dbo].[purchase_lines] ADD CONSTRAINT [FK_purchase_lines_invoice] FOREIGN KEY ([purchaseInvoiceId]) REFERENCES [dbo].[purchase_invoices] ([id]) ON DELETE CASCADE;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'purchase_invoices_companyId_branchId_date_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.purchase_invoices') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'companyId,branchId,date')
    CREATE INDEX [purchase_invoices_companyId_branchId_date_idx] ON [dbo].[purchase_invoices] ([companyId], [branchId], [date]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'purchase_invoices_companyId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.purchase_invoices') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'companyId')
    CREATE INDEX [purchase_invoices_companyId_idx] ON [dbo].[purchase_invoices] ([companyId]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.purchase_invoices') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'invoiceNo' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [purchase_invoices_invoiceNo_key] ON [dbo].[purchase_invoices] ([invoiceNo]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_invoices') AND name = N'purchase_invoices_vendorInvoiceNo_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.purchase_invoices') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'vendorInvoiceNo')
    CREATE INDEX [purchase_invoices_vendorInvoiceNo_idx] ON [dbo].[purchase_invoices] ([vendorInvoiceNo]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'purchase_lines_itemId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.purchase_lines') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'itemId')
    CREATE INDEX [purchase_lines_itemId_idx] ON [dbo].[purchase_lines] ([itemId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.purchase_lines') AND name = N'purchase_lines_purchaseInvoiceId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.purchase_lines') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'purchaseInvoiceId')
    CREATE INDEX [purchase_lines_purchaseInvoiceId_idx] ON [dbo].[purchase_lines] ([purchaseInvoiceId]);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.purchase_lines', N'U') IS NOT NULL DROP TABLE [dbo].[purchase_lines];
IF OBJECT_ID(N'dbo.purchase_invoices', N'U') IS NOT NULL DROP TABLE [dbo].[purchase_invoices];
IF OBJECT_ID(N'dbo.document_counters', N'U') IS NOT NULL DROP TABLE [dbo].[document_counters];
");
        }
    }
}
