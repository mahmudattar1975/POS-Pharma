using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dotnetpos.Migrations
{
    /// <inheritdoc />
    public partial class AddCustVendorManufacturers : Migration
    {
        // These three tables already exist on the shared dotnet_pos database (created and
        // populated by the React app's Prisma migrations: 157 vendors, 298 manufacturers),
        // so every statement is guarded: on an existing database this migration only records
        // EF model ownership; on a fresh database it creates the tables exactly as scaffolded.
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.CustVendor', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CustVendor] (
        [VendorID] int IDENTITY(1,1) NOT NULL,
        [VendorNo] nvarchar(50) NOT NULL,
        [TypeFlag] int NOT NULL,
        [VendorNameAr] nvarchar(150) NOT NULL,
        [VendorNameEn] nvarchar(150) NOT NULL,
        [Phone] nvarchar(50) NOT NULL,
        [VatNumber] nvarchar(50) NULL,
        [Category] nvarchar(100) NULL,
        [CreditLimit] decimal(12,2) NULL,
        [SettlementDays] int NULL,
        [VatType] int NULL,
        [GlnNo] nvarchar(50) NULL,
        [BonusDiscountSetNo] int NULL,
        [LimitationSetNo] int NULL,
        [Notes] nvarchar(2000) NULL,
        [IsActive] bit NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_CustVendor] PRIMARY KEY CLUSTERED ([VendorID] ASC)
    );
END
IF OBJECT_ID(N'dbo.Manufacturers', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Manufacturers] (
        [ManufacturerID] int IDENTITY(1,1) NOT NULL,
        [CompanyNo] nvarchar(50) NOT NULL,
        [ManufacturerNameAr] nvarchar(150) NOT NULL,
        [ManufacturerNameEn] nvarchar(150) NOT NULL,
        [Details] nvarchar(2000) NULL,
        [IsActive] bit NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Manufacturers] PRIMARY KEY CLUSTERED ([ManufacturerID] ASC)
    );
END
IF OBJECT_ID(N'dbo.ManufacturerLegacyCodes', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ManufacturerLegacyCodes] (
        [ManufacturerLegacyCodeID] int IDENTITY(1,1) NOT NULL,
        [ManufacturerID] int NOT NULL,
        [LegacyCode] nvarchar(50) NOT NULL,
        CONSTRAINT [PK_ManufacturerLegacyCodes] PRIMARY KEY CLUSTERED ([ManufacturerLegacyCodeID] ASC),
        CONSTRAINT [FK_ManufacturerLegacyCodes_Manufacturers_ManufacturerID]
            FOREIGN KEY ([ManufacturerID]) REFERENCES [dbo].[Manufacturers] ([ManufacturerID]) ON DELETE NO ACTION
    );
END
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes i
    JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
    JOIN sys.columns c ON i.object_id = c.object_id AND ic.column_id = c.column_id
    WHERE i.object_id = OBJECT_ID(N'dbo.CustVendor') AND c.name = N'VendorNo' AND i.is_unique = 1)
    CREATE UNIQUE INDEX [IX_CustVendor_VendorNo] ON [dbo].[CustVendor] ([VendorNo]);
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes i
    JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
    JOIN sys.columns c ON i.object_id = c.object_id AND ic.column_id = c.column_id
    WHERE i.object_id = OBJECT_ID(N'dbo.Manufacturers') AND c.name = N'CompanyNo' AND i.is_unique = 1)
    CREATE UNIQUE INDEX [IX_Manufacturers_CompanyNo] ON [dbo].[Manufacturers] ([CompanyNo]);
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes i
    JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
    JOIN sys.columns c ON i.object_id = c.object_id AND ic.column_id = c.column_id
    WHERE i.object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND c.name = N'LegacyCode' AND i.is_unique = 1)
    CREATE UNIQUE INDEX [IX_ManufacturerLegacyCodes_LegacyCode] ON [dbo].[ManufacturerLegacyCodes] ([LegacyCode]);
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes i
    JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
    JOIN sys.columns c ON i.object_id = c.object_id AND ic.column_id = c.column_id
    WHERE i.object_id = OBJECT_ID(N'dbo.ManufacturerLegacyCodes') AND c.name = N'ManufacturerID')
    CREATE INDEX [IX_ManufacturerLegacyCodes_ManufacturerID] ON [dbo].[ManufacturerLegacyCodes] ([ManufacturerID]);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.ManufacturerLegacyCodes', N'U') IS NOT NULL DROP TABLE [dbo].[ManufacturerLegacyCodes];
IF OBJECT_ID(N'dbo.Manufacturers', N'U') IS NOT NULL DROP TABLE [dbo].[Manufacturers];
IF OBJECT_ID(N'dbo.CustVendor', N'U') IS NOT NULL DROP TABLE [dbo].[CustVendor];
");
        }
    }
}
