using Microsoft.EntityFrameworkCore;
using PharmaApp.DataBase;
using PharmaApp.Entity.Models;

namespace PharmaApp.Security;

// Effective-permission resolution shared by the authorization filter and token issuance.
// Authority order: company-scoped role grants (active roles only) plus direct allows
// minus direct denies. Deny-by-default: a user with no roles has no permissions. There
// is deliberately no IsAdmin shortcut here (Phase 4): the seeded ADMIN role holds every
// code, and cashier writes keep the assignment in sync with the IsAdmin flag.
public static class PermissionService
{
    public const string DefaultCompanyId = "cc-co-001";
    public const int MaxFailedLogins = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    public static async Task<HashSet<string>> EffectivePermissionsAsync(
        AppDbContext db, Cashier cashier, string companyId, CancellationToken ct = default)
    {
        var rolePerms = await db.CashierRoles
            .Where(cr => cr.CashierId == cashier.Id && cr.Role!.CompanyId == companyId && cr.Role.IsActive)
            .SelectMany(cr => cr.Role.Permissions.Select(rp => rp.PermissionCode))
            .ToListAsync(ct);
        var effective = new HashSet<string>(rolePerms, StringComparer.OrdinalIgnoreCase);

        var overrides = await db.CashierPermissionOverrides
            .Where(o => o.CashierId == cashier.Id)
            .ToListAsync(ct);
        foreach (var o in overrides)
        {
            if (o.IsAllow) effective.Add(o.PermissionCode);
            else effective.Remove(o.PermissionCode);
        }
        return effective;
    }

    public static async Task<List<string>> RoleCodesAsync(
        AppDbContext db, int cashierId, string companyId, CancellationToken ct = default)
    {
        return await db.CashierRoles
            .Where(cr => cr.CashierId == cashierId && cr.Role!.CompanyId == companyId && cr.Role.IsActive)
            .Select(cr => cr.Role.Code)
            .Distinct()
            .OrderBy(code => code)
            .ToListAsync(ct);
    }

    // Bumps the counter embedded in issued JWTs so permission changes take effect on the
    // next protected request instead of at token expiry (12h). ExecuteUpdate bypasses the
    // audit interceptor on purpose: the bump is a system action, not a user edit.
    public static async Task BumpPermissionVersionAsync(
        AppDbContext db, IEnumerable<int> cashierIds, CancellationToken ct = default)
    {
        var ids = cashierIds.Distinct().ToList();
        if (ids.Count == 0) return;
        await db.Cashiers
            .Where(c => ids.Contains(c.Id))
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.PermissionVersion, c => c.PermissionVersion + 1), ct);
    }

    // Company owning a branch id (terminal branch -> tenant company). Null when the branch
    // is unknown; callers fall back to DefaultCompanyId.
    public static async Task<string?> CompanyForBranchAsync(AppDbContext db, string? branchId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(branchId)) return null;
        var branch = await db.Branches.FirstOrDefaultAsync(b => b.Id == branchId, ct);
        return branch?.CompanyId;
    }
}
