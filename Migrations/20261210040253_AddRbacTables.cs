using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dotnetpos.Migrations
{
    /// <inheritdoc />
    public partial class AddRbacTables : Migration
    {
        // RBAC Phase 1 baseline, guarded: the same statements as the shared Prisma
        // migration 20261210170000_rbac_users_permissions (cashier extensions, the six
        // role/permission tables, permission catalogue + default roles/matrix seeds and
        // the backfill), with sqlcmd GO separators stripped for the EF batch executor.
        // Applying this on the shared database is a no-op (everything is
        // existence-guarded) and records EF model ownership; on a fresh database it
        // recreates the schema and seeds exactly as the Prisma side does.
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

BEGIN TRY
BEGIN TRAN;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'Email')
    ALTER TABLE [dbo].[cashier] ADD [Email] NVARCHAR(150) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'Phone')
    ALTER TABLE [dbo].[cashier] ADD [Phone] NVARCHAR(30) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'DefaultBranchId')
    ALTER TABLE [dbo].[cashier] ADD [DefaultBranchId] NVARCHAR(100) NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'MustChangePassword')
    ALTER TABLE [dbo].[cashier] ADD [MustChangePassword] BIT NOT NULL CONSTRAINT [DF_cashier_MustChangePassword] DEFAULT (0);
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'FailedLoginCount')
    ALTER TABLE [dbo].[cashier] ADD [FailedLoginCount] INT NOT NULL CONSTRAINT [DF_cashier_FailedLoginCount] DEFAULT (0);
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'LockedUntil')
    ALTER TABLE [dbo].[cashier] ADD [LockedUntil] DATETIME2 NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'LastLoginAt')
    ALTER TABLE [dbo].[cashier] ADD [LastLoginAt] DATETIME2 NULL;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'PermissionVersion')
    ALTER TABLE [dbo].[cashier] ADD [PermissionVersion] INT NOT NULL CONSTRAINT [DF_cashier_PermissionVersion] DEFAULT (1);


-- roles ----------------------------------------------------------------------
IF OBJECT_ID(N'dbo.roles') IS NULL
BEGIN
    CREATE TABLE [dbo].[roles] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [CompanyId] NVARCHAR(100) NOT NULL CONSTRAINT [DF_roles_CompanyId] DEFAULT (N'cc-co-001'),
        [Code] NVARCHAR(50) NOT NULL,
        [NameEn] NVARCHAR(100) NOT NULL,
        [NameAr] NVARCHAR(100) NOT NULL,
        [Description] NVARCHAR(500) NULL,
        [IsSystem] BIT NOT NULL CONSTRAINT [DF_roles_IsSystem] DEFAULT (0),
        [IsActive] BIT NOT NULL CONSTRAINT [DF_roles_IsActive] DEFAULT (1),
        [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_roles_CreatedAt] DEFAULT (sysdatetime()),
        [UpdatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_roles_UpdatedAt] DEFAULT (sysdatetime()),
        [CreatedBy] NVARCHAR(30) NULL,
        [UpdatedBy] NVARCHAR(30) NULL,
        [CreatedById] INT NULL,
        [UpdatedById] INT NULL,
        CONSTRAINT [roles_pkey] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [UX_roles_company_code] UNIQUE NONCLUSTERED ([CompanyId], [Code]),
        CONSTRAINT [FK_roles_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_roles_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION
    );
END;

-- permissions catalogue --------------------------------------------------------
IF OBJECT_ID(N'dbo.permissions') IS NULL
BEGIN
    CREATE TABLE [dbo].[permissions] (
        [Code] NVARCHAR(80) NOT NULL,
        [Module] NVARCHAR(50) NOT NULL,
        [NameEn] NVARCHAR(150) NOT NULL,
        [NameAr] NVARCHAR(150) NULL,
        [CreatedBy] NVARCHAR(30) NULL,
        [UpdatedBy] NVARCHAR(30) NULL,
        [CreatedById] INT NULL,
        [UpdatedById] INT NULL,
        CONSTRAINT [permissions_pkey] PRIMARY KEY CLUSTERED ([Code]),
        CONSTRAINT [FK_permissions_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_permissions_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION
    );
END;

-- role_permissions -------------------------------------------------------------
IF OBJECT_ID(N'dbo.role_permissions') IS NULL
BEGIN
    CREATE TABLE [dbo].[role_permissions] (
        [RoleId] INT NOT NULL,
        [PermissionCode] NVARCHAR(80) NOT NULL,
        [CreatedBy] NVARCHAR(30) NULL,
        [UpdatedBy] NVARCHAR(30) NULL,
        [CreatedById] INT NULL,
        [UpdatedById] INT NULL,
        CONSTRAINT [role_permissions_pkey] PRIMARY KEY CLUSTERED ([RoleId], [PermissionCode]),
        CONSTRAINT [FK_role_permissions_role] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[roles]([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_role_permissions_permission] FOREIGN KEY ([PermissionCode]) REFERENCES [dbo].[permissions]([Code]) ON DELETE NO ACTION,
        CONSTRAINT [FK_role_permissions_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_role_permissions_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION
    );
END;

-- cashier_roles ----------------------------------------------------------------
IF OBJECT_ID(N'dbo.cashier_roles') IS NULL
BEGIN
    CREATE TABLE [dbo].[cashier_roles] (
        [CashierId] INT NOT NULL,
        [RoleId] INT NOT NULL,
        [CreatedBy] NVARCHAR(30) NULL,
        [UpdatedBy] NVARCHAR(30) NULL,
        [CreatedById] INT NULL,
        [UpdatedById] INT NULL,
        CONSTRAINT [cashier_roles_pkey] PRIMARY KEY CLUSTERED ([CashierId], [RoleId]),
        CONSTRAINT [FK_cashier_roles_cashier] FOREIGN KEY ([CashierId]) REFERENCES [dbo].[cashier]([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_cashier_roles_role] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[roles]([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_cashier_roles_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_cashier_roles_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION
    );
END;

-- cashier_branches -------------------------------------------------------------
IF OBJECT_ID(N'dbo.cashier_branches') IS NULL
BEGIN
    CREATE TABLE [dbo].[cashier_branches] (
        [CashierId] INT NOT NULL,
        [CompanyId] NVARCHAR(100) NOT NULL CONSTRAINT [DF_cashier_branches_CompanyId] DEFAULT (N'cc-co-001'),
        [BranchId] NVARCHAR(100) NOT NULL,
        [CreatedBy] NVARCHAR(30) NULL,
        [UpdatedBy] NVARCHAR(30) NULL,
        [CreatedById] INT NULL,
        [UpdatedById] INT NULL,
        CONSTRAINT [cashier_branches_pkey] PRIMARY KEY CLUSTERED ([CashierId], [BranchId]),
        CONSTRAINT [FK_cashier_branches_cashier] FOREIGN KEY ([CashierId]) REFERENCES [dbo].[cashier]([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_cashier_branches_branch_company] FOREIGN KEY ([CompanyId], [BranchId]) REFERENCES [dbo].[branches]([CompanyId], [id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_cashier_branches_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_cashier_branches_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION
    );
END;

-- cashier_permission_overrides ---------------------------------------------------
IF OBJECT_ID(N'dbo.cashier_permission_overrides') IS NULL
BEGIN
    CREATE TABLE [dbo].[cashier_permission_overrides] (
        [CashierId] INT NOT NULL,
        [PermissionCode] NVARCHAR(80) NOT NULL,
        [IsAllow] BIT NOT NULL,
        [CreatedBy] NVARCHAR(30) NULL,
        [UpdatedBy] NVARCHAR(30) NULL,
        [CreatedById] INT NULL,
        [UpdatedById] INT NULL,
        CONSTRAINT [cashier_permission_overrides_pkey] PRIMARY KEY CLUSTERED ([CashierId], [PermissionCode]),
        CONSTRAINT [FK_cashier_permission_overrides_cashier] FOREIGN KEY ([CashierId]) REFERENCES [dbo].[cashier]([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_cashier_permission_overrides_permission] FOREIGN KEY ([PermissionCode]) REFERENCES [dbo].[permissions]([Code]) ON DELETE NO ACTION,
        CONSTRAINT [FK_cashier_permission_overrides_createdBy_cashier] FOREIGN KEY ([CreatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_cashier_permission_overrides_updatedBy_cashier] FOREIGN KEY ([UpdatedById]) REFERENCES [dbo].[cashier]([Id]) ON DELETE NO ACTION
    );
END;

-- Seed: permission catalogue -----------------------------------------------------
INSERT INTO [dbo].[permissions] ([Code], [Module], [NameEn], [NameAr])
SELECT v.[Code], v.[Module], v.[NameEn], v.[NameAr] FROM (VALUES
  (N'pos.sale.create', N'pos', N'Create sales', N'إنشاء مبيعات'),
  (N'pos.sale.void', N'pos', N'Void sales', N'إلغاء مبيعات'),
  (N'pos.return.create', N'pos', N'Create returns', N'إنشاء مرتجعات'),
  (N'pos.price.override', N'pos', N'Override prices', N'تجاوز الأسعار'),
  (N'pos.discount.manual', N'pos', N'Manual discounts', N'خصومات يدوية'),
  (N'shift.open', N'shift', N'Open shift', N'فتح شيفت'),
  (N'shift.close', N'shift', N'Close shift', N'إغلاق شيفت'),
  (N'shift.paidInOut', N'shift', N'Shift paid-in/out', N'إيداع/سحب الشيفت'),
  (N'shift.viewOthers', N'shift', N'View other cashiers shifts', N'عرض شيفتات الآخرين'),
  (N'inventory.items.edit', N'inventory', N'Edit items', N'تحرير الأصناف'),
  (N'inventory.items.import', N'inventory', N'Import items', N'استيراد الأصناف'),
  (N'inventory.items.delete', N'inventory', N'Delete items', N'حذف الأصناف'),
  (N'inventory.stock.adjust', N'inventory', N'Adjust stock', N'تسويات المخزون'),
  (N'inventory.transfers.request', N'inventory', N'Request stock transfers', N'طلب تحويلات مخزون'),
  (N'inventory.transfers.approve', N'inventory', N'Approve stock transfers', N'اعتماد تحويلات المخزون'),
  (N'inventory.transfers.reject', N'inventory', N'Reject stock transfers', N'رفض تحويلات المخزون'),
  (N'purchasing.invoice.create', N'purchasing', N'Create purchase invoices', N'إنشاء فواتير شراء'),
  (N'purchasing.invoice.approve', N'purchasing', N'Approve purchase invoices', N'اعتماد فواتير الشراء'),
  (N'purchasing.returns.create', N'purchasing', N'Create purchase returns', N'إنشاء مرتجعات شراء'),
  (N'purchasing.vendors.edit', N'purchasing', N'Edit vendors', N'تحرير الموردين'),
  (N'delivery.orders.create', N'delivery', N'Create delivery orders', N'إنشاء طلبات توصيل'),
  (N'delivery.orders.dispatch', N'delivery', N'Dispatch delivery orders', N'إرسال طلبات التوصيل'),
  (N'delivery.couriers.manage', N'delivery', N'Manage couriers', N'إدارة المندوبين'),
  (N'delivery.settings.edit', N'delivery', N'Edit delivery settings', N'تحرير إعدادات التوصيل'),
  (N'masters.brands.edit', N'masters', N'Edit brands', N'تحرير العلامات'),
  (N'masters.units.edit', N'masters', N'Edit units', N'تحرير الوحدات'),
  (N'masters.locations.edit', N'masters', N'Edit locations', N'تحرير المواقع'),
  (N'masters.categories.edit', N'masters', N'Edit categories', N'تحرير التصنيفات'),
  (N'masters.manufacturers.edit', N'masters', N'Edit manufacturers', N'تحرير الشركات المصنعة'),
  (N'reports.view', N'reports', N'View reports', N'عرض التقارير'),
  (N'reports.financial', N'reports', N'Financial reports', N'التقارير المالية'),
  (N'settings.hardware.edit', N'settings', N'Edit hardware settings', N'تحرير إعدادات الأجهزة'),
  (N'settings.branches.edit', N'settings', N'Edit branches', N'تحرير الفروع'),
  (N'settings.zatca', N'settings', N'ZATCA settings', N'إعدادات زاتكا'),
  (N'settings.rsd', N'settings', N'RSD settings', N'إعدادات الرصد'),
  (N'settings.wasfaty', N'settings', N'Wasfaty settings', N'إعدادات وصفتي'),
  (N'admin.users.manage', N'admin', N'Manage users', N'إدارة المستخدمين'),
  (N'admin.roles.manage', N'admin', N'Manage roles', N'إدارة الأدوار'),
  (N'admin.audit.view', N'admin', N'View audit trail', N'عرض سجل التدقيق')
) AS v([Code], [Module], [NameEn], [NameAr])
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[permissions] p WHERE p.[Code] = v.[Code]);

-- Seed: default roles for the default company -----------------------------------
INSERT INTO [dbo].[roles] ([CompanyId], [Code], [NameEn], [NameAr], [Description], [IsSystem], [IsActive])
SELECT v.[CompanyId], v.[Code], v.[NameEn], v.[NameAr], v.[Description], v.[IsSystem], v.[IsActive] FROM (VALUES
  (N'cc-co-001', N'ADMIN', N'Administrator', N'مدير النظام', N'All permissions (transitional superuser = IsAdmin)', 1, 1),
  (N'cc-co-001', N'PHARMACIST', N'Pharmacist in charge', N'صيدلي مسؤول', N'Dispensing, shifts, stock and delivery supervision', 1, 1),
  (N'cc-co-001', N'CASHIER', N'Cashier', N'كاشير', N'Selling and own shift only', 1, 1),
  (N'cc-co-001', N'INVENTORY_MANAGER', N'Inventory Manager', N'مسؤول مخزون', N'Item master, imports, adjustments and transfers', 1, 1),
  (N'cc-co-001', N'PURCHASING_OFFICER', N'Purchasing Officer', N'مسؤول مشتريات', N'Purchase invoices, returns and vendors', 1, 1),
  (N'cc-co-001', N'REPORT_VIEWER', N'Report Viewer', N'مشاهد تقارير', N'Reports only, no writes', 1, 1),
  (N'cc-co-001', N'DELIVERY_SUPERVISOR', N'Delivery Supervisor', N'مشرف توصيل', N'Delivery orders, couriers and settings', 1, 1),
  (N'cc-co-001', N'AUDITOR', N'Auditor', N'مدقق', N'Financial reports and audit trail, read-only', 1, 1)
) AS v([CompanyId], [Code], [NameEn], [NameAr], [Description], [IsSystem], [IsActive])
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[roles] r WHERE r.[CompanyId] = v.[CompanyId] AND r.[Code] = v.[Code]);

-- Seed: role permission matrix (idempotent) --------------------------------------
INSERT INTO [dbo].[role_permissions] ([RoleId], [PermissionCode])
SELECT r.[Id], p.[Code] FROM [dbo].[roles] r JOIN [dbo].[permissions] p ON 1=1
WHERE r.[CompanyId] = N'cc-co-001' AND r.[Code] = N'ADMIN'
  AND NOT EXISTS (SELECT 1 FROM [dbo].[role_permissions] rp WHERE rp.[RoleId] = r.[Id] AND rp.[PermissionCode] = p.[Code]);

INSERT INTO [dbo].[role_permissions] ([RoleId], [PermissionCode])
SELECT r.[Id], p.[Code] FROM [dbo].[roles] r JOIN [dbo].[permissions] p ON p.[Code] IN (
  N'pos.sale.create', N'pos.sale.void', N'pos.return.create', N'pos.price.override', N'pos.discount.manual',
  N'shift.open', N'shift.close', N'shift.paidInOut',
  N'inventory.items.edit', N'inventory.stock.adjust', N'inventory.transfers.request',
  N'delivery.orders.create', N'delivery.orders.dispatch', N'delivery.couriers.manage', N'reports.view')
WHERE r.[CompanyId] = N'cc-co-001' AND r.[Code] = N'PHARMACIST'
  AND NOT EXISTS (SELECT 1 FROM [dbo].[role_permissions] rp WHERE rp.[RoleId] = r.[Id] AND rp.[PermissionCode] = p.[Code]);

INSERT INTO [dbo].[role_permissions] ([RoleId], [PermissionCode])
SELECT r.[Id], p.[Code] FROM [dbo].[roles] r JOIN [dbo].[permissions] p ON p.[Code] IN (
  N'pos.sale.create', N'shift.open', N'delivery.orders.create')
WHERE r.[CompanyId] = N'cc-co-001' AND r.[Code] = N'CASHIER'
  AND NOT EXISTS (SELECT 1 FROM [dbo].[role_permissions] rp WHERE rp.[RoleId] = r.[Id] AND rp.[PermissionCode] = p.[Code]);

INSERT INTO [dbo].[role_permissions] ([RoleId], [PermissionCode])
SELECT r.[Id], p.[Code] FROM [dbo].[roles] r JOIN [dbo].[permissions] p ON p.[Code] IN (
  N'inventory.items.edit', N'inventory.items.import', N'inventory.items.delete', N'inventory.stock.adjust',
  N'inventory.transfers.request', N'inventory.transfers.approve', N'inventory.transfers.reject',
  N'masters.brands.edit', N'masters.units.edit', N'masters.locations.edit', N'masters.categories.edit', N'masters.manufacturers.edit',
  N'delivery.couriers.manage', N'reports.view')
WHERE r.[CompanyId] = N'cc-co-001' AND r.[Code] = N'INVENTORY_MANAGER'
  AND NOT EXISTS (SELECT 1 FROM [dbo].[role_permissions] rp WHERE rp.[RoleId] = r.[Id] AND rp.[PermissionCode] = p.[Code]);

INSERT INTO [dbo].[role_permissions] ([RoleId], [PermissionCode])
SELECT r.[Id], p.[Code] FROM [dbo].[roles] r JOIN [dbo].[permissions] p ON p.[Code] IN (
  N'purchasing.invoice.create', N'purchasing.invoice.approve', N'purchasing.returns.create', N'purchasing.vendors.edit',
  N'inventory.items.edit', N'reports.view')
WHERE r.[CompanyId] = N'cc-co-001' AND r.[Code] = N'PURCHASING_OFFICER'
  AND NOT EXISTS (SELECT 1 FROM [dbo].[role_permissions] rp WHERE rp.[RoleId] = r.[Id] AND rp.[PermissionCode] = p.[Code]);

INSERT INTO [dbo].[role_permissions] ([RoleId], [PermissionCode])
SELECT r.[Id], p.[Code] FROM [dbo].[roles] r JOIN [dbo].[permissions] p ON p.[Code] IN (
  N'reports.view', N'reports.financial')
WHERE r.[CompanyId] = N'cc-co-001' AND r.[Code] = N'REPORT_VIEWER'
  AND NOT EXISTS (SELECT 1 FROM [dbo].[role_permissions] rp WHERE rp.[RoleId] = r.[Id] AND rp.[PermissionCode] = p.[Code]);

INSERT INTO [dbo].[role_permissions] ([RoleId], [PermissionCode])
SELECT r.[Id], p.[Code] FROM [dbo].[roles] r JOIN [dbo].[permissions] p ON p.[Code] IN (
  N'delivery.orders.create', N'delivery.orders.dispatch', N'delivery.couriers.manage', N'delivery.settings.edit',
  N'pos.sale.create', N'shift.open')
WHERE r.[CompanyId] = N'cc-co-001' AND r.[Code] = N'DELIVERY_SUPERVISOR'
  AND NOT EXISTS (SELECT 1 FROM [dbo].[role_permissions] rp WHERE rp.[RoleId] = r.[Id] AND rp.[PermissionCode] = p.[Code]);

INSERT INTO [dbo].[role_permissions] ([RoleId], [PermissionCode])
SELECT r.[Id], p.[Code] FROM [dbo].[roles] r JOIN [dbo].[permissions] p ON p.[Code] IN (
  N'reports.view', N'reports.financial', N'admin.audit.view')
WHERE r.[CompanyId] = N'cc-co-001' AND r.[Code] = N'AUDITOR'
  AND NOT EXISTS (SELECT 1 FROM [dbo].[role_permissions] rp WHERE rp.[RoleId] = r.[Id] AND rp.[PermissionCode] = p.[Code]);

-- Backfill: existing admins receive the Admin role; everyone gets the main branch ----------
INSERT INTO [dbo].[cashier_roles] ([CashierId], [RoleId])
SELECT c.[Id], r.[Id] FROM [dbo].[cashier] c
JOIN [dbo].[roles] r ON r.[CompanyId] = N'cc-co-001' AND r.[Code] = N'ADMIN'
WHERE c.[IsAdmin] = 1
  AND NOT EXISTS (SELECT 1 FROM [dbo].[cashier_roles] cr WHERE cr.[CashierId] = c.[Id] AND cr.[RoleId] = r.[Id]);

UPDATE [dbo].[cashier] SET [DefaultBranchId] = N'cc-br-001' WHERE [DefaultBranchId] IS NULL;

INSERT INTO [dbo].[cashier_branches] ([CashierId], [CompanyId], [BranchId])
SELECT c.[Id], N'cc-co-001', N'cc-br-001' FROM [dbo].[cashier] c
WHERE EXISTS (SELECT 1 FROM [dbo].[branches] b WHERE b.[CompanyId] = N'cc-co-001' AND b.[id] = N'cc-br-001')
  AND NOT EXISTS (SELECT 1 FROM [dbo].[cashier_branches] cb WHERE cb.[CashierId] = c.[Id] AND cb.[BranchId] = N'cc-br-001');

COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DROP TABLE IF EXISTS [dbo].[cashier_permission_overrides];
DROP TABLE IF EXISTS [dbo].[cashier_branches];
DROP TABLE IF EXISTS [dbo].[cashier_roles];
DROP TABLE IF EXISTS [dbo].[role_permissions];
DROP TABLE IF EXISTS [dbo].[permissions];
DROP TABLE IF EXISTS [dbo].[roles];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'PermissionVersion') ALTER TABLE [dbo].[cashier] DROP COLUMN [PermissionVersion];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'LastLoginAt') ALTER TABLE [dbo].[cashier] DROP COLUMN [LastLoginAt];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'LockedUntil') ALTER TABLE [dbo].[cashier] DROP COLUMN [LockedUntil];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'FailedLoginCount') ALTER TABLE [dbo].[cashier] DROP COLUMN [FailedLoginCount];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'MustChangePassword') ALTER TABLE [dbo].[cashier] DROP COLUMN [MustChangePassword];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'DefaultBranchId') ALTER TABLE [dbo].[cashier] DROP COLUMN [DefaultBranchId];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'Phone') ALTER TABLE [dbo].[cashier] DROP COLUMN [Phone];
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.cashier') AND name = N'Email') ALTER TABLE [dbo].[cashier] DROP COLUMN [Email];
");
        }
    }
}
