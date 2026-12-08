using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dotnetpos.Migrations
{
    /// <inheritdoc />
    public partial class MirrorStockTransfers : Migration
    {
        // Guarded baseline for the stock-transfer ledger generated from the live dbo
        // schema (tables, composite branch FKs, unique keys, indexes and the
        // stock_transfer_no_seq sequence). Applying this on the shared database is a
        // no-op; on a fresh database it recreates the objects exactly as they exist.
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.sequences WHERE [name] = N'stock_transfer_no_seq' AND [schema_id] = SCHEMA_ID(N'dbo'))
    CREATE SEQUENCE [dbo].[stock_transfer_no_seq] AS INT START WITH 1 INCREMENT BY 1;
IF OBJECT_ID(N'dbo.stock_transfers', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stock_transfers] (
        [id] nvarchar(100) NOT NULL,
        [transferNo] nvarchar(50) NOT NULL,
        [companyId] nvarchar(100) NOT NULL DEFAULT (N'cc-co-001'),
        [fromBranchId] nvarchar(100) NOT NULL,
        [toBranchId] nvarchar(100) NOT NULL,
        [status] nvarchar(20) NOT NULL DEFAULT (N'pending'),
        [notes] nvarchar(1000) NULL,
        [requestedBy] nvarchar(100) NULL,
        [requestedAt] datetime2 NOT NULL DEFAULT (sysdatetime()),
        [decidedBy] nvarchar(100) NULL,
        [decidedAt] datetime2 NULL,
        [decisionNote] nvarchar(1000) NULL,
        [createdAt] datetime2 NOT NULL DEFAULT (sysdatetime()),
        [updatedAt] datetime2 NOT NULL DEFAULT (sysdatetime()),
        CONSTRAINT [stock_transfers_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF OBJECT_ID(N'dbo.stock_transfer_lines', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stock_transfer_lines] (
        [id] nvarchar(100) NOT NULL,
        [transferId] nvarchar(100) NOT NULL,
        [lineNo] int NOT NULL,
        [itemId] nvarchar(100) NOT NULL,
        [itemRowId] decimal(8,0) NOT NULL,
        [itemNameEn] nvarchar(100) NOT NULL,
        [itemNameAr] nvarchar(200) NOT NULL,
        [batchNo] nvarchar(50) NOT NULL,
        [qty] int NOT NULL,
        [unitCost] decimal(12,3) NULL,
        CONSTRAINT [stock_transfer_lines_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_stock_transfers_from_branch_company')
    ALTER TABLE [dbo].[stock_transfers] ADD CONSTRAINT [FK_stock_transfers_from_branch_company] FOREIGN KEY ([companyId], [fromBranchId]) REFERENCES [dbo].[branches] ([companyId], [id]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_stock_transfers_to_branch_company')
    ALTER TABLE [dbo].[stock_transfers] ADD CONSTRAINT [FK_stock_transfers_to_branch_company] FOREIGN KEY ([companyId], [toBranchId]) REFERENCES [dbo].[branches] ([companyId], [id]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_stock_transfer_lines_transfer')
    ALTER TABLE [dbo].[stock_transfer_lines] ADD CONSTRAINT [FK_stock_transfer_lines_transfer] FOREIGN KEY ([transferId]) REFERENCES [dbo].[stock_transfers] ([id]) ON DELETE CASCADE;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'stock_transfers_companyId_fromBranchId_status_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.stock_transfers') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'companyId,fromBranchId,status')
    CREATE INDEX [stock_transfers_companyId_fromBranchId_status_idx] ON [dbo].[stock_transfers] ([companyId], [fromBranchId], [status]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'stock_transfers_companyId_status_requestedAt_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.stock_transfers') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'companyId,status,requestedAt')
    CREATE INDEX [stock_transfers_companyId_status_requestedAt_idx] ON [dbo].[stock_transfers] ([companyId], [status], [requestedAt]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.stock_transfers') AND name = N'stock_transfers_companyId_toBranchId_status_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.stock_transfers') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'companyId,toBranchId,status')
    CREATE INDEX [stock_transfers_companyId_toBranchId_status_idx] ON [dbo].[stock_transfers] ([companyId], [toBranchId], [status]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.stock_transfers') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'transferNo' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [stock_transfers_transferNo_key] ON [dbo].[stock_transfers] ([transferNo]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND name = N'stock_transfer_lines_transferId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'transferId')
    CREATE INDEX [stock_transfer_lines_transferId_idx] ON [dbo].[stock_transfer_lines] ([transferId]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.stock_transfer_lines') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'transferId,lineNo' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [stock_transfer_lines_transferId_lineNo_key] ON [dbo].[stock_transfer_lines] ([transferId], [lineNo]);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.stock_transfer_lines', N'U') IS NOT NULL DROP TABLE [dbo].[stock_transfer_lines];
IF OBJECT_ID(N'dbo.stock_transfers', N'U') IS NOT NULL DROP TABLE [dbo].[stock_transfers];
IF EXISTS (SELECT 1 FROM sys.sequences WHERE [name] = N'stock_transfer_no_seq' AND [schema_id] = SCHEMA_ID(N'dbo')) DROP SEQUENCE [dbo].[stock_transfer_no_seq];
");
        }
    }
}
