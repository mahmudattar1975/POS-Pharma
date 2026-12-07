using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dotnetpos.Migrations
{
    /// <inheritdoc />
    public partial class MirrorPharmacyAppTables : Migration
    {
        // Guarded baseline for the Pharmacy-App-owned tables mirrored into this EF model.
        // Every statement is existence-guarded (generated from the live dbo schema), so
        // applying this on the shared database is a no-op; on a fresh database it recreates
        // the tables, keys, foreign keys and indexes exactly as they exist today.
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.branches', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[branches] (
        [id] nvarchar(100) NOT NULL,
        [code] nvarchar(50) NOT NULL,
        [nameEn] nvarchar(100) NOT NULL,
        [nameAr] nvarchar(100) NOT NULL,
        [address] nvarchar(100) NULL,
        [phone] nvarchar(100) NULL,
        [vatNumber] nvarchar(100) NULL,
        [crNumber] nvarchar(100) NULL,
        [glnNo] nvarchar(50) NULL,
        [costCenterId] nvarchar(100) NULL,
        [isActive] bit NOT NULL DEFAULT ((1)),
        [createdAt] datetime2 NOT NULL DEFAULT (getdate()),
        [companyId] nvarchar(100) NOT NULL DEFAULT (N'cc-co-001'),
        CONSTRAINT [branches_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Categories] (
        [CategoryID] int IDENTITY(1,1) NOT NULL,
        [CategoryCode] nvarchar(50) NOT NULL,
        [CategoryNameAr] nvarchar(150) NOT NULL,
        [CategoryNameEn] nvarchar(150) NOT NULL,
        [ParentCategoryID] int NULL,
        [IsActive] bit NOT NULL DEFAULT ((1)),
        CONSTRAINT [Categories_pkey] PRIMARY KEY CLUSTERED ([CategoryID] ASC)
    );
END
IF OBJECT_ID(N'dbo.BrandMaster', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BrandMaster] (
        [BrandID] int IDENTITY(1,1) NOT NULL,
        [BrandCode] nvarchar(50) NOT NULL,
        [BrandNameEn] nvarchar(150) NOT NULL,
        [BrandNameAr] nvarchar(150) NOT NULL,
        [ManufacturerID] int NULL,
        [CountryOfOrigin] nvarchar(100) NULL,
        [IsActive] bit NOT NULL DEFAULT ((1)),
        CONSTRAINT [BrandMaster_pkey] PRIMARY KEY CLUSTERED ([BrandID] ASC)
    );
END
IF OBJECT_ID(N'dbo.Locations', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Locations] (
        [LocationID] int IDENTITY(1,1) NOT NULL,
        [LocationCode] nvarchar(50) NOT NULL,
        [LocationNameAr] nvarchar(150) NOT NULL,
        [LocationNameEn] nvarchar(150) NOT NULL,
        [IsActive] bit NOT NULL DEFAULT ((1)),
        CONSTRAINT [Locations_pkey] PRIMARY KEY CLUSTERED ([LocationID] ASC)
    );
END
IF OBJECT_ID(N'dbo.Units', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Units] (
        [UnitID] int IDENTITY(1,1) NOT NULL,
        [UnitCode] nvarchar(50) NOT NULL,
        [UnitNameAr] nvarchar(150) NOT NULL,
        [UnitNameEn] nvarchar(150) NOT NULL,
        [IsActive] bit NOT NULL DEFAULT ((1)),
        CONSTRAINT [Units_pkey] PRIMARY KEY CLUSTERED ([UnitID] ASC)
    );
END
IF OBJECT_ID(N'dbo.UnitLegacyCodes', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UnitLegacyCodes] (
        [UnitLegacyCodeID] int IDENTITY(1,1) NOT NULL,
        [UnitID] int NOT NULL,
        [LegacyCode] nvarchar(50) NOT NULL,
        CONSTRAINT [UnitLegacyCodes_pkey] PRIMARY KEY CLUSTERED ([UnitLegacyCodeID] ASC)
    );
END
IF OBJECT_ID(N'dbo.items', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[items] (
        [id] decimal(8,0) NOT NULL DEFAULT ((0)),
        [itemCode] nvarchar(50) NULL,
        [itemNo] decimal(8,0) NULL,
        [barcode] nvarchar(50) NOT NULL,
        [gtin] nvarchar(32) NULL,
        [nameAr] nvarchar(100) NOT NULL,
        [nameEn] nvarchar(100) NOT NULL,
        [genericName] nvarchar(100) NULL,
        [activeIngredient] nvarchar(100) NULL,
        [strength] nvarchar(50) NULL,
        [dosageForm] nvarchar(100) NULL,
        [routeOfAdministration] nvarchar(100) NULL,
        [categoryId] int NULL,
        [subCategoryId] int NULL,
        [category] nvarchar(100) NOT NULL,
        [brandId] int NULL,
        [itemType] nvarchar(50) NULL,
        [manufacturerId] int NULL,
        [manufacturerNo] nvarchar(50) NULL,
        [vendorId] int NULL,
        [vendorNo] nvarchar(50) NULL,
        [unitId] int NULL,
        [unit] nvarchar(100) NOT NULL,
        [packSize] int NULL,
        [controlledStatus] nvarchar(100) NULL,
        [drugClass] nvarchar(100) NULL,
        [atcCode] nvarchar(50) NULL,
        [sfdaRegistrationNo] nvarchar(50) NULL,
        [countryOfOrigin] nvarchar(100) NULL,
        [storageCondition] nvarchar(100) NULL,
        [basePrice] decimal(12,3) NOT NULL,
        [costPrice] decimal(12,3) NULL,
        [vatRate] decimal(6,4) NOT NULL,
        [reorderLevel] int NOT NULL,
        [minimumStock] int NULL,
        [maximumStock] int NULL,
        [LocationCode] nvarchar(50) NOT NULL,
        [RegistratioNo] nvarchar(50) NOT NULL,
        [isActive] bit NOT NULL DEFAULT ((1)),
        [requiresBatchTracking] bit NOT NULL,
        [requiresExpiryDate] bit NOT NULL DEFAULT ((1)),
        [requiresSerialNumber] bit NOT NULL DEFAULT ((0)),
        [requiresPrescription] bit NOT NULL DEFAULT ((0)),
        [isControlledDrug] bit NOT NULL DEFAULT ((0)),
        [isNarcotic] bit NOT NULL DEFAULT ((0)),
        [isTaxable] bit NOT NULL DEFAULT ((1)),
        [isTemperatureSensitive] bit NOT NULL DEFAULT ((0)),
        [isCosmeticBarcode] bit NOT NULL DEFAULT ((0)),
        [legacyId] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_items] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF OBJECT_ID(N'dbo.ItemBarcodes', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ItemBarcodes] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [Barcode] nvarchar(50) NOT NULL,
        [ItemId] decimal(8,0) NOT NULL,
        CONSTRAINT [ItemBarcodes_pkey] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
IF OBJECT_ID(N'dbo.CatalogueVersion', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CatalogueVersion] (
        [Id] tinyint NOT NULL,
        [Version] bigint NOT NULL,
        [ItemsCount] bigint NOT NULL,
        [AliasesCount] bigint NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_CatalogueVersion] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
IF OBJECT_ID(N'dbo.batches', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[batches] (
        [id] nvarchar(100) NOT NULL,
        [batchNo] nvarchar(50) NOT NULL,
        [expiryDate] datetime2 NOT NULL,
        [receivedDate] datetime2 NOT NULL,
        [qtyOnHand] int NOT NULL,
        [purchasePrice] decimal(12,3) NOT NULL,
        [purchaseDiscountPercent] decimal(6,4) NOT NULL,
        [costPrice] decimal(12,3) NOT NULL,
        [gtin] nvarchar(100) NULL,
        [salePriceOverride] decimal(12,3) NULL,
        [branchId] nvarchar(100) NOT NULL DEFAULT (N'cc-br-001'),
        [companyId] nvarchar(100) NOT NULL DEFAULT (N'cc-co-001'),
        [itemId] decimal(8,0) NOT NULL,
        CONSTRAINT [batches_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF OBJECT_ID(N'dbo.sales', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[sales] (
        [id] nvarchar(100) NOT NULL,
        [invoiceNo] nvarchar(50) NOT NULL,
        [invoiceType] nvarchar(100) NOT NULL,
        [date] datetime2 NOT NULL,
        [createdAt] datetime2 NOT NULL DEFAULT (getdate()),
        [customerId] nvarchar(100) NULL,
        [customerNameAr] nvarchar(100) NULL,
        [customerNameEn] nvarchar(100) NULL,
        [subtotalExclVat] decimal(12,3) NOT NULL,
        [totalDiscount] decimal(12,3) NOT NULL,
        [totalVatAmount] decimal(12,3) NOT NULL,
        [totalInclVat] decimal(12,3) NOT NULL,
        [zatcaQrBase64] nvarchar(max) NOT NULL,
        [zatcaStatus] nvarchar(100) NOT NULL,
        [status] nvarchar(100) NOT NULL,
        [cashierName] nvarchar(100) NOT NULL,
        [pointsEarned] int NULL,
        [pointsRedeemed] int NULL,
        [pointsEarnedClawedBack] int NULL,
        [pointsRedeemedRefunded] int NULL,
        [prescriptionSource] nvarchar(100) NULL,
        [prescriptionWasfatyRefNo] nvarchar(50) NULL,
        [prescriberName] nvarchar(100) NULL,
        [prescriberId] nvarchar(100) NULL,
        [prescriptionId] nvarchar(100) NULL,
        [prescriptionDate] datetime2 NULL,
        [patientNationalId] nvarchar(100) NULL,
        [branchId] nvarchar(100) NOT NULL DEFAULT (N'cc-br-001'),
        [companyId] nvarchar(100) NOT NULL DEFAULT (N'cc-co-001'),
        CONSTRAINT [sales_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF OBJECT_ID(N'dbo.sale_lines', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[sale_lines] (
        [id] nvarchar(100) NOT NULL,
        [saleId] nvarchar(100) NOT NULL,
        [itemNameAr] nvarchar(100) NOT NULL,
        [itemNameEn] nvarchar(100) NOT NULL,
        [batchId] nvarchar(100) NOT NULL,
        [batchNo] nvarchar(50) NOT NULL,
        [expiryDate] datetime2 NOT NULL,
        [qty] int NOT NULL,
        [unitPrice] decimal(12,3) NOT NULL,
        [vatRate] decimal(6,4) NOT NULL,
        [offerLabel] nvarchar(100) NULL,
        [manualDiscountType] nvarchar(100) NULL,
        [manualDiscountValue] decimal(12,3) NULL,
        [discountAmount] decimal(12,3) NOT NULL,
        [netExclVat] decimal(12,3) NOT NULL,
        [vatAmount] decimal(12,3) NOT NULL,
        [totalInclVat] decimal(12,3) NOT NULL,
        [returnedQty] int NOT NULL DEFAULT ((0)),
        [controlledStatus] nvarchar(100) NULL,
        [itemId] decimal(8,0) NOT NULL,
        [gtin] nvarchar(14) NULL,
        CONSTRAINT [sale_lines_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF OBJECT_ID(N'dbo.payments', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[payments] (
        [id] nvarchar(100) NOT NULL,
        [saleId] nvarchar(100) NOT NULL,
        [method] nvarchar(100) NOT NULL,
        [amount] decimal(12,3) NOT NULL,
        [cardNetwork] nvarchar(100) NULL,
        [insuranceCompany] nvarchar(100) NULL,
        [insuranceApprovalCode] nvarchar(50) NULL,
        CONSTRAINT [payments_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF OBJECT_ID(N'dbo.return_records', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[return_records] (
        [id] nvarchar(100) NOT NULL,
        [returnNo] nvarchar(50) NOT NULL,
        [date] datetime2 NOT NULL,
        [originalInvoiceId] nvarchar(100) NOT NULL,
        [originalInvoiceNo] nvarchar(50) NOT NULL,
        [totalRefund] decimal(12,3) NOT NULL,
        [reason] nvarchar(100) NOT NULL,
        [branchId] nvarchar(100) NOT NULL DEFAULT (N'cc-br-001'),
        [companyId] nvarchar(100) NOT NULL DEFAULT (N'cc-co-001'),
        CONSTRAINT [return_records_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF OBJECT_ID(N'dbo.return_lines', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[return_lines] (
        [id] nvarchar(100) NOT NULL,
        [returnRecordId] nvarchar(100) NOT NULL,
        [saleLineId] nvarchar(100) NOT NULL,
        [itemNameEn] nvarchar(100) NOT NULL,
        [qty] int NOT NULL,
        [refundAmount] decimal(12,3) NOT NULL,
        CONSTRAINT [return_lines_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF OBJECT_ID(N'dbo.receiving_backup_events', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[receiving_backup_events] (
        [id] nvarchar(100) NOT NULL,
        [kind] nvarchar(10) NOT NULL,
        [branchId] nvarchar(100) NOT NULL,
        [batchNo] nvarchar(50) NOT NULL,
        [qty] int NOT NULL,
        [cashierId] int NOT NULL,
        [createdAt] datetime2 NOT NULL DEFAULT (sysutcdatetime()),
        [companyId] nvarchar(100) NOT NULL DEFAULT (N'cc-co-001'),
        [itemId] decimal(8,0) NOT NULL,
        CONSTRAINT [receiving_backup_events_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF OBJECT_ID(N'dbo.offers', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[offers] (
        [id] nvarchar(100) NOT NULL,
        [type] nvarchar(100) NOT NULL,
        [percent] decimal(6,4) NULL,
        [value] decimal(12,3) NULL,
        [buyQty] int NULL,
        [freeQty] int NULL,
        [activeFrom] datetime2 NOT NULL,
        [activeTo] datetime2 NOT NULL,
        [label] nvarchar(100) NOT NULL,
        [itemId] decimal(8,0) NOT NULL,
        CONSTRAINT [offers_pkey] PRIMARY KEY CLUSTERED ([id] ASC)
    );
END
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'Categories_ParentCategoryID_fkey')
    ALTER TABLE [dbo].[Categories] ADD CONSTRAINT [Categories_ParentCategoryID_fkey] FOREIGN KEY ([ParentCategoryID]) REFERENCES [dbo].[Categories] ([CategoryID]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'BrandMaster_ManufacturerID_fkey')
    ALTER TABLE [dbo].[BrandMaster] ADD CONSTRAINT [BrandMaster_ManufacturerID_fkey] FOREIGN KEY ([ManufacturerID]) REFERENCES [dbo].[Manufacturers] ([ManufacturerID]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'UnitLegacyCodes_UnitID_fkey')
    ALTER TABLE [dbo].[UnitLegacyCodes] ADD CONSTRAINT [UnitLegacyCodes_UnitID_fkey] FOREIGN KEY ([UnitID]) REFERENCES [dbo].[Units] ([UnitID]) ON DELETE CASCADE;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'items_brandId_fkey')
    ALTER TABLE [dbo].[items] ADD CONSTRAINT [items_brandId_fkey] FOREIGN KEY ([brandId]) REFERENCES [dbo].[BrandMaster] ([BrandID]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'items_categoryId_fkey')
    ALTER TABLE [dbo].[items] ADD CONSTRAINT [items_categoryId_fkey] FOREIGN KEY ([categoryId]) REFERENCES [dbo].[Categories] ([CategoryID]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'items_manufacturerId_fkey')
    ALTER TABLE [dbo].[items] ADD CONSTRAINT [items_manufacturerId_fkey] FOREIGN KEY ([manufacturerId]) REFERENCES [dbo].[Manufacturers] ([ManufacturerID]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'items_subCategoryId_fkey')
    ALTER TABLE [dbo].[items] ADD CONSTRAINT [items_subCategoryId_fkey] FOREIGN KEY ([subCategoryId]) REFERENCES [dbo].[Categories] ([CategoryID]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'items_unitId_fkey')
    ALTER TABLE [dbo].[items] ADD CONSTRAINT [items_unitId_fkey] FOREIGN KEY ([unitId]) REFERENCES [dbo].[Units] ([UnitID]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'items_vendorId_fkey')
    ALTER TABLE [dbo].[items] ADD CONSTRAINT [items_vendorId_fkey] FOREIGN KEY ([vendorId]) REFERENCES [dbo].[CustVendor] ([VendorID]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'sale_lines_saleId_fkey')
    ALTER TABLE [dbo].[sale_lines] ADD CONSTRAINT [sale_lines_saleId_fkey] FOREIGN KEY ([saleId]) REFERENCES [dbo].[sales] ([id]) ON DELETE CASCADE;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'payments_saleId_fkey')
    ALTER TABLE [dbo].[payments] ADD CONSTRAINT [payments_saleId_fkey] FOREIGN KEY ([saleId]) REFERENCES [dbo].[sales] ([id]) ON DELETE CASCADE;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'return_records_originalInvoiceId_fkey')
    ALTER TABLE [dbo].[return_records] ADD CONSTRAINT [return_records_originalInvoiceId_fkey] FOREIGN KEY ([originalInvoiceId]) REFERENCES [dbo].[sales] ([id]) ON DELETE NO ACTION;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'return_lines_returnRecordId_fkey')
    ALTER TABLE [dbo].[return_lines] ADD CONSTRAINT [return_lines_returnRecordId_fkey] FOREIGN KEY ([returnRecordId]) REFERENCES [dbo].[return_records] ([id]) ON DELETE CASCADE;
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.branches') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'code' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [branches_code_key] ON [dbo].[branches] ([code]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'branches_companyId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.branches') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'companyId')
    CREATE INDEX [branches_companyId_idx] ON [dbo].[branches] ([companyId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.branches') AND name = N'branches_isActive_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.branches') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'isActive')
    CREATE INDEX [branches_isActive_idx] ON [dbo].[branches] ([isActive]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.Categories') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'CategoryCode' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [Categories_CategoryCode_key] ON [dbo].[Categories] ([CategoryCode]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.BrandMaster') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'BrandCode' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [BrandMaster_BrandCode_key] ON [dbo].[BrandMaster] ([BrandCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.BrandMaster') AND name = N'BrandMaster_ManufacturerID_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.BrandMaster') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'ManufacturerID')
    CREATE INDEX [BrandMaster_ManufacturerID_idx] ON [dbo].[BrandMaster] ([ManufacturerID]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Locations') AND name = N'Locations_IsActive_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.Locations') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'IsActive')
    CREATE INDEX [Locations_IsActive_idx] ON [dbo].[Locations] ([IsActive]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.Locations') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'LocationCode' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [Locations_LocationCode_key] ON [dbo].[Locations] ([LocationCode]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.Units') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'UnitCode' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [Units_UnitCode_key] ON [dbo].[Units] ([UnitCode]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'LegacyCode' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [UnitLegacyCodes_LegacyCode_key] ON [dbo].[UnitLegacyCodes] ([LegacyCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND name = N'UnitLegacyCodes_UnitID_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.UnitLegacyCodes') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'UnitID')
    CREATE INDEX [UnitLegacyCodes_UnitID_idx] ON [dbo].[UnitLegacyCodes] ([UnitID]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_atcCode_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'atcCode')
    CREATE INDEX [items_atcCode_idx] ON [dbo].[items] ([atcCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_barcode_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'barcode')
    CREATE INDEX [items_barcode_idx] ON [dbo].[items] ([barcode]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'barcode' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [items_barcode_noncosmetic_key] ON [dbo].[items] ([barcode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_brandId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'brandId')
    CREATE INDEX [items_brandId_idx] ON [dbo].[items] ([brandId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_categoryId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'categoryId')
    CREATE INDEX [items_categoryId_idx] ON [dbo].[items] ([categoryId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_gtin_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'gtin')
    CREATE INDEX [items_gtin_idx] ON [dbo].[items] ([gtin]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_isActive_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'isActive')
    CREATE INDEX [items_isActive_idx] ON [dbo].[items] ([isActive]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'itemCode' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [items_itemCode_key] ON [dbo].[items] ([itemCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_itemNo_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'itemNo')
    CREATE INDEX [items_itemNo_idx] ON [dbo].[items] ([itemNo]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'legacyId' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [items_legacyId_key] ON [dbo].[items] ([legacyId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_manufacturerId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'manufacturerId')
    CREATE INDEX [items_manufacturerId_idx] ON [dbo].[items] ([manufacturerId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_manufacturerNo_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'manufacturerNo')
    CREATE INDEX [items_manufacturerNo_idx] ON [dbo].[items] ([manufacturerNo]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_sfdaRegistrationNo_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'sfdaRegistrationNo')
    CREATE INDEX [items_sfdaRegistrationNo_idx] ON [dbo].[items] ([sfdaRegistrationNo]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_subCategoryId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'subCategoryId')
    CREATE INDEX [items_subCategoryId_idx] ON [dbo].[items] ([subCategoryId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_unitId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'unitId')
    CREATE INDEX [items_unitId_idx] ON [dbo].[items] ([unitId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_vendorId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'vendorId')
    CREATE INDEX [items_vendorId_idx] ON [dbo].[items] ([vendorId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'items_vendorNo_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'vendorNo')
    CREATE INDEX [items_vendorNo_idx] ON [dbo].[items] ([vendorNo]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.items') AND name = N'IX_items_nameEn_id') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.items') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'nameEn,id')
    CREATE INDEX [IX_items_nameEn_id] ON [dbo].[items] ([nameEn], [id]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'Barcode' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [ItemBarcodes_Barcode_key] ON [dbo].[ItemBarcodes] ([Barcode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND name = N'ItemBarcodes_ItemId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.ItemBarcodes') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'ItemId')
    CREATE INDEX [ItemBarcodes_ItemId_idx] ON [dbo].[ItemBarcodes] ([ItemId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'batches_branchId_itemId_batchNo_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.batches') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'branchId,itemId,batchNo')
    CREATE INDEX [batches_branchId_itemId_batchNo_idx] ON [dbo].[batches] ([branchId], [itemId], [batchNo]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.batches') AND name = N'batches_companyId_branchId_itemId_batchNo_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.batches') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'companyId,branchId,itemId,batchNo')
    CREATE INDEX [batches_companyId_branchId_itemId_batchNo_idx] ON [dbo].[batches] ([companyId], [branchId], [itemId], [batchNo]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'sales_branchId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.sales') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'branchId')
    CREATE INDEX [sales_branchId_idx] ON [dbo].[sales] ([branchId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.sales') AND name = N'sales_companyId_branchId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.sales') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'companyId,branchId')
    CREATE INDEX [sales_companyId_branchId_idx] ON [dbo].[sales] ([companyId], [branchId]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.sales') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'invoiceNo' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [sales_invoiceNo_key] ON [dbo].[sales] ([invoiceNo]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'return_records_branchId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.return_records') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'branchId')
    CREATE INDEX [return_records_branchId_idx] ON [dbo].[return_records] ([branchId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.return_records') AND name = N'return_records_companyId_branchId_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.return_records') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'companyId,branchId')
    CREATE INDEX [return_records_companyId_branchId_idx] ON [dbo].[return_records] ([companyId], [branchId]);
IF NOT EXISTS (SELECT 1 FROM (SELECT i2.is_unique, STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.return_records') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.is_unique, i2.index_id) q WHERE q.cols = N'returnNo' AND q.is_unique = 1)
    CREATE UNIQUE INDEX [return_records_returnNo_key] ON [dbo].[return_records] ([returnNo]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'receiving_backup_events_branch_item_batch_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'branchId,itemId,batchNo')
    CREATE INDEX [receiving_backup_events_branch_item_batch_idx] ON [dbo].[receiving_backup_events] ([branchId], [itemId], [batchNo]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND name = N'receiving_backup_events_companyId_branchId_itemId_batchNo_idx') AND NOT EXISTS (SELECT 1 FROM (SELECT STRING_AGG(c2.name, ',') WITHIN GROUP (ORDER BY ic2.key_ordinal) AS cols FROM sys.indexes i2 JOIN sys.index_columns ic2 ON i2.object_id = ic2.object_id AND i2.index_id = ic2.index_id AND ic2.key_ordinal > 0 JOIN sys.columns c2 ON i2.object_id = c2.object_id AND ic2.column_id = c2.column_id WHERE i2.object_id = OBJECT_ID(N'dbo.receiving_backup_events') AND i2.type_desc = 'NONCLUSTERED' GROUP BY i2.index_id) q WHERE q.cols = N'companyId,branchId,itemId,batchNo')
    CREATE INDEX [receiving_backup_events_companyId_branchId_itemId_batchNo_idx] ON [dbo].[receiving_backup_events] ([companyId], [branchId], [itemId], [batchNo]);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.offers', N'U') IS NOT NULL DROP TABLE [dbo].[offers];
IF OBJECT_ID(N'dbo.receiving_backup_events', N'U') IS NOT NULL DROP TABLE [dbo].[receiving_backup_events];
IF OBJECT_ID(N'dbo.return_lines', N'U') IS NOT NULL DROP TABLE [dbo].[return_lines];
IF OBJECT_ID(N'dbo.return_records', N'U') IS NOT NULL DROP TABLE [dbo].[return_records];
IF OBJECT_ID(N'dbo.payments', N'U') IS NOT NULL DROP TABLE [dbo].[payments];
IF OBJECT_ID(N'dbo.sale_lines', N'U') IS NOT NULL DROP TABLE [dbo].[sale_lines];
IF OBJECT_ID(N'dbo.sales', N'U') IS NOT NULL DROP TABLE [dbo].[sales];
IF OBJECT_ID(N'dbo.batches', N'U') IS NOT NULL DROP TABLE [dbo].[batches];
IF OBJECT_ID(N'dbo.CatalogueVersion', N'U') IS NOT NULL DROP TABLE [dbo].[CatalogueVersion];
IF OBJECT_ID(N'dbo.ItemBarcodes', N'U') IS NOT NULL DROP TABLE [dbo].[ItemBarcodes];
IF OBJECT_ID(N'dbo.items', N'U') IS NOT NULL DROP TABLE [dbo].[items];
IF OBJECT_ID(N'dbo.UnitLegacyCodes', N'U') IS NOT NULL DROP TABLE [dbo].[UnitLegacyCodes];
IF OBJECT_ID(N'dbo.Units', N'U') IS NOT NULL DROP TABLE [dbo].[Units];
IF OBJECT_ID(N'dbo.Locations', N'U') IS NOT NULL DROP TABLE [dbo].[Locations];
IF OBJECT_ID(N'dbo.BrandMaster', N'U') IS NOT NULL DROP TABLE [dbo].[BrandMaster];
IF OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL DROP TABLE [dbo].[Categories];
IF OBJECT_ID(N'dbo.branches', N'U') IS NOT NULL DROP TABLE [dbo].[branches];
");
        }
    }
}
