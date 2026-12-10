using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dotnetpos.Migrations
{
    /// <inheritdoc />
    public partial class SeedMorePermissionCodes : Migration
    {
        // Guarded seed for the three Phase-4 permission codes (incentives.*,
        // notifications.manage) and their ADMIN grants - same statements as the shared
        // Prisma migration 20261210180000_more_permission_codes. Data-only migration:
        // the model snapshot is unchanged.
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT INTO [dbo].[permissions] ([Code], [Module], [NameEn], [NameAr])
SELECT v.[Code], v.[Module], v.[NameEn], v.[NameAr] FROM (VALUES
  (N'incentives.items.manage', N'incentives', N'Manage incentive items', N'إدارة عناصر الحوافز'),
  (N'incentives.records.create', N'incentives', N'Create incentive records', N'إنشاء سجلات حوافز'),
  (N'notifications.manage', N'notifications', N'Manage notification settings and dispatch', N'إدارة إعدادات الإشعارات والإرسال')
) AS v([Code], [Module], [NameEn], [NameAr])
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[permissions] p WHERE p.[Code] = v.[Code]);

INSERT INTO [dbo].[role_permissions] ([RoleId], [PermissionCode])
SELECT r.[Id], p.[Code] FROM [dbo].[roles] r JOIN [dbo].[permissions] p ON p.[Code] IN (
  N'incentives.items.manage', N'incentives.records.create', N'notifications.manage')
WHERE r.[Code] = N'ADMIN'
  AND NOT EXISTS (SELECT 1 FROM [dbo].[role_permissions] rp WHERE rp.[RoleId] = r.[Id] AND rp.[PermissionCode] = p.[Code]);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE FROM [dbo].[role_permissions] WHERE [PermissionCode] IN (N'incentives.items.manage', N'incentives.records.create', N'notifications.manage');
DELETE FROM [dbo].[permissions] WHERE [Code] IN (N'incentives.items.manage', N'incentives.records.create', N'notifications.manage');
");
        }
    }
}
