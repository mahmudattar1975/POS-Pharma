using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaApp.DataBase;
using PharmaApp.Entity.Models;
using PharmaApp.Security;

namespace PharmaApp.Controllers;

// User administration (RBAC Phase 2): profile, branch assignments, role assignments,
// password reset and lockout release. Every action requires admin.users.manage (the
// transitional IsAdmin superuser bypass lives in PermissionService). PermissionVersion
// is bumped whenever assignments change so issued JWTs lose effect immediately.
[Authorize]
[RequirePermission("admin.users.manage")]
[Route("Cashier")]
public class CashierController : Controller
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<Cashier> _hasher = new();

    public CashierController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    private int CurrentCashierId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<string> ResolveCompanyIdAsync(CancellationToken ct)
    {
        var fromClaim = User.FindFirstValue("companyId");
        if (!string.IsNullOrWhiteSpace(fromClaim)) return fromClaim;
        var fromBranch = await PermissionService.CompanyForBranchAsync(_db, _config["BranchId"], ct);
        return fromBranch ?? PermissionService.DefaultCompanyId;
    }

    public class CashierResponse
    {
        public int Id { get; set; }
        public string Username { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool IsActive { get; set; }
        public bool IsAdmin { get; set; }
        public string? DefaultBranchId { get; set; }
        public List<string> BranchIds { get; set; } = new();
        public List<int> RoleIds { get; set; } = new();
        public List<string> RoleCodes { get; set; } = new();
        public bool MustChangePassword { get; set; }
        public DateTime? LockedUntil { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public int PermissionVersion { get; set; }
        public List<PermissionOverrideInput> PermissionOverrides { get; set; } = new();
    }

    public class PermissionOverrideInput
    {
        public string Code { get; set; } = default!;
        public bool IsAllow { get; set; }
    }

    public class CreateCashierRequest
    {
        public string Username { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool IsAdmin { get; set; } = false;
        public string? DefaultBranchId { get; set; }
        public List<string>? BranchIds { get; set; }
        public List<int>? RoleIds { get; set; }
        public List<PermissionOverrideInput>? PermissionOverrides { get; set; }
    }

    public class UpdateCashierRequest
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsAdmin { get; set; }
        public string? DefaultBranchId { get; set; }
        public List<string>? BranchIds { get; set; }
        public List<int>? RoleIds { get; set; }
        public List<PermissionOverrideInput>? PermissionOverrides { get; set; }
    }

    public class ResetPasswordRequest
    {
        public string NewPassword { get; set; } = default!;
    }

    private static CashierResponse ToResponse(Cashier cashier) => new()
    {
        Id = cashier.Id,
        Username = cashier.Username,
        FullName = cashier.FullName,
        Email = cashier.Email,
        Phone = cashier.Phone,
        IsActive = cashier.IsActive,
        IsAdmin = cashier.IsAdmin,
        DefaultBranchId = cashier.DefaultBranchId,
        BranchIds = cashier.Branches.Select(b => b.BranchId).OrderBy(x => x).ToList(),
        RoleIds = cashier.Roles.Select(r => r.RoleId).OrderBy(x => x).ToList(),
        RoleCodes = cashier.Roles.Select(r => r.Role!.Code).OrderBy(x => x).ToList(),
        MustChangePassword = cashier.MustChangePassword,
        LockedUntil = cashier.LockedUntil,
        LastLoginAt = cashier.LastLoginAt,
        PermissionVersion = cashier.PermissionVersion,
        PermissionOverrides = cashier.PermissionOverrides
            .Select(o => new PermissionOverrideInput { Code = o.PermissionCode, IsAllow = o.IsAllow })
            .OrderBy(o => o.Code)
            .ToList(),
    };

    private async Task<Cashier?> LoadWithAssignmentsAsync(int id, CancellationToken ct)
    {
        return await _db.Cashiers
            .Include(c => c.Roles).ThenInclude(r => r.Role)
            .Include(c => c.Branches)
            .Include(c => c.PermissionOverrides)
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    private async Task<string?> ValidateBranchesAsync(List<string> branchIds, string companyId, CancellationToken ct)
    {
        foreach (var branchId in branchIds.Distinct())
        {
            var exists = await _db.Branches.AnyAsync(b => b.Id == branchId && b.CompanyId == companyId, ct);
            if (!exists) return $"Branch '{branchId}' was not found in this company.";
        }
        return null;
    }

    private async Task<string?> ValidateRolesAsync(List<int> roleIds, string companyId, CancellationToken ct)
    {
        foreach (var roleId in roleIds.Distinct())
        {
            var exists = await _db.Roles.AnyAsync(r => r.Id == roleId && r.CompanyId == companyId, ct);
            if (!exists) return $"Role {roleId} was not found in this company.";
        }
        return null;
    }

    private async Task<List<PermissionOverrideInput>?> ValidateOverridesAsync(
        List<PermissionOverrideInput>? overrides, CancellationToken ct)
    {
        if (overrides == null) return null;
        var distinct = new List<PermissionOverrideInput>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var o in overrides)
        {
            var code = o?.Code?.Trim().ToLowerInvariant() ?? string.Empty;
            if (code.Length == 0 || !seen.Add(code)) continue;
            distinct.Add(new PermissionOverrideInput { Code = code, IsAllow = o!.IsAllow });
        }
        if (distinct.Count == 0) return distinct;
        var codes = distinct.Select(o => o.Code).ToList();
        var known = await _db.Permissions.Where(p => codes.Contains(p.Code.ToLower())).Select(p => p.Code).ToListAsync(ct);
        return known.Count == distinct.Count ? distinct : null;
    }

    // GET /Cashier?search= - full directory for the Users screen (assignments included).
    [HttpGet]
    public async Task<IActionResult> Index(string? search, CancellationToken ct)
    {
        var query = _db.Cashiers
            .Include(c => c.Roles).ThenInclude(r => r.Role)
            .Include(c => c.Branches)
            .Include(c => c.PermissionOverrides)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c => c.Username.Contains(term) || c.FullName.Contains(term) || (c.Email != null && c.Email.Contains(term)));
        }
        var cashiers = await query.OrderBy(c => c.Username).ToListAsync(ct);
        return Ok(cashiers.Select(ToResponse).ToList());
    }

    // POST /Cashier/Create - admin-created users must change their temporary password on first login.
    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] CreateCashierRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request?.Username) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest("Username and password are required.");
        if (request.Password.Length < 8)
            return BadRequest("Password must be at least 8 characters.");
        if (string.IsNullOrWhiteSpace(request.FullName))
            return BadRequest("Full name is required.");

        var companyId = await ResolveCompanyIdAsync(ct);
        if (await _db.Cashiers.AnyAsync(c => c.Username == request.Username, ct))
            return BadRequest("That username is already taken.");

        var branchIds = (request.BranchIds ?? new List<string>()).Where(b => !string.IsNullOrWhiteSpace(b)).Select(b => b.Trim()).Distinct().ToList();
        if (!string.IsNullOrWhiteSpace(request.DefaultBranchId) && !branchIds.Contains(request.DefaultBranchId.Trim()))
            branchIds.Add(request.DefaultBranchId.Trim());
        if (branchIds.Count == 0)
            return BadRequest("Assign at least one branch to the user.");
        var branchError = await ValidateBranchesAsync(branchIds, companyId, ct);
        if (branchError != null) return BadRequest(branchError);

        var roleIds = (request.RoleIds ?? new List<int>()).Distinct().ToList();
        var roleError = await ValidateRolesAsync(roleIds, companyId, ct);
        if (roleError != null) return BadRequest(roleError);
        var overrides = await ValidateOverridesAsync(request.PermissionOverrides, ct);
        if (request.PermissionOverrides != null && overrides == null)
            return BadRequest("Unknown permission code in the overrides.");
        if (request.IsAdmin)
        {
            var adminRole = await _db.Roles.FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Code == "ADMIN", ct);
            if (adminRole != null && !roleIds.Contains(adminRole.Id)) roleIds.Add(adminRole.Id);
        }

        var cashier = new Cashier
        {
            Username = request.Username.Trim(),
            FullName = request.FullName.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            IsAdmin = request.IsAdmin,
            IsActive = true,
            MustChangePassword = true,
            PermissionVersion = 1,
            DefaultBranchId = string.IsNullOrWhiteSpace(request.DefaultBranchId) ? branchIds[0] : request.DefaultBranchId.Trim(),
            CreatedOn = DateTime.Now,
        };
        cashier.PasswordHash = _hasher.HashPassword(cashier, request.Password);
        foreach (var branchId in branchIds)
            cashier.Branches.Add(new CashierBranch { CompanyId = companyId, BranchId = branchId });
        foreach (var roleId in roleIds)
            cashier.Roles.Add(new CashierRole { RoleId = roleId });
        if (overrides != null)
            foreach (var o in overrides)
                cashier.PermissionOverrides.Add(new CashierPermissionOverride { PermissionCode = o.Code, IsAllow = o.IsAllow });

        _db.Cashiers.Add(cashier);
        await _db.SaveChangesAsync(ct);
        var saved = await LoadWithAssignmentsAsync(cashier.Id, ct);
        return Ok(saved == null ? null : ToResponse(saved));
    }

    // PUT /Cashier/Update/{id} - null BranchIds/RoleIds leave assignments unchanged; a
    // provided list replaces them (branches must stay non-empty and contain the default).
    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCashierRequest request, CancellationToken ct)
    {
        if (request == null) return BadRequest("Request body is required.");
        var companyId = await ResolveCompanyIdAsync(ct);
        var cashier = await LoadWithAssignmentsAsync(id, ct);
        if (cashier == null) return NotFound("Cashier not found.");

        if (request.IsActive == false && id == CurrentCashierId)
            return BadRequest("You cannot deactivate your own account.");
        if (cashier.IsAdmin && request.IsActive == false)
        {
            var otherAdmins = await _db.Cashiers.CountAsync(c => c.IsAdmin && c.IsActive && c.Id != id, ct);
            if (otherAdmins == 0) return BadRequest("Cannot deactivate the last active administrator.");
        }

        var permissionsTouched = false;
        if (!string.IsNullOrWhiteSpace(request.FullName)) cashier.FullName = request.FullName.Trim();
        if (request.Email != null) cashier.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        if (request.Phone != null) cashier.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        if (request.IsActive != null && request.IsActive.Value != cashier.IsActive)
        {
            cashier.IsActive = request.IsActive.Value;
            permissionsTouched = true;
        }
        if (request.IsAdmin != null && request.IsAdmin.Value != cashier.IsAdmin)
        {
            cashier.IsAdmin = request.IsAdmin.Value;
            permissionsTouched = true;
        }
        if (request.DefaultBranchId != null)
        {
            var next = string.IsNullOrWhiteSpace(request.DefaultBranchId) ? null : request.DefaultBranchId.Trim();
            if (next != cashier.DefaultBranchId)
            {
                cashier.DefaultBranchId = next;
                permissionsTouched = true;
            }
        }

        if (request.BranchIds != null)
        {
            var branchIds = request.BranchIds.Where(b => !string.IsNullOrWhiteSpace(b)).Select(b => b.Trim()).Distinct().ToList();
            var error = await ValidateBranchesAsync(branchIds, companyId, ct);
            if (error != null) return BadRequest(error);
            if (cashier.DefaultBranchId != null && !branchIds.Contains(cashier.DefaultBranchId))
                return BadRequest("Branch assignments must include the default branch.");
            if (branchIds.Count == 0)
                return BadRequest("Assign at least one branch to the user.");
            cashier.Branches.Clear();
            foreach (var branchId in branchIds)
                cashier.Branches.Add(new CashierBranch { CompanyId = companyId, BranchId = branchId });
            permissionsTouched = true;
        }

        if (request.RoleIds != null)
        {
            var roleIds = request.RoleIds.Distinct().ToList();
            var error = await ValidateRolesAsync(roleIds, companyId, ct);
            if (error != null) return BadRequest(error);
            cashier.Roles.Clear();
            foreach (var roleId in roleIds)
                cashier.Roles.Add(new CashierRole { RoleId = roleId });
            permissionsTouched = true;
        }

        if (request.PermissionOverrides != null)
        {
            var overrides = await ValidateOverridesAsync(request.PermissionOverrides, ct);
            if (overrides == null) return BadRequest("Unknown permission code in the overrides.");
            cashier.PermissionOverrides.Clear();
            foreach (var o in overrides)
                cashier.PermissionOverrides.Add(new CashierPermissionOverride { PermissionCode = o.Code, IsAllow = o.IsAllow });
            permissionsTouched = true;
        }

        // Keep the seeded ADMIN role in lockstep with the transitional IsAdmin flag so DB
        // permission checks (no superuser bypass since Phase 4) agree with the legacy flag.
        var adminRoleForSync = await _db.Roles.FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Code == "ADMIN", ct);
        if (adminRoleForSync != null)
        {
            var finalIsAdmin = request.IsAdmin ?? cashier.IsAdmin;
            var hasAdminRole = cashier.Roles.Any(r => r.RoleId == adminRoleForSync.Id);
            if (finalIsAdmin && !hasAdminRole)
            {
                cashier.Roles.Add(new CashierRole { RoleId = adminRoleForSync.Id });
                permissionsTouched = true;
            }
            else if (!finalIsAdmin && hasAdminRole)
            {
                var link = cashier.Roles.First(r => r.RoleId == adminRoleForSync.Id);
                cashier.Roles.Remove(link);
                permissionsTouched = true;
            }
        }

        if (permissionsTouched) cashier.PermissionVersion++;
        await _db.SaveChangesAsync(ct);
        var saved = await LoadWithAssignmentsAsync(id, ct);
        return Ok(saved == null ? null : ToResponse(saved));
    }

    // POST /Cashier/ResetPassword/{id} - sets a temporary password, forces change at next
    // login, clears any lockout and bumps PermissionVersion (existing JWTs lose effect).
    [HttpPost("ResetPassword/{id}")]
    public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request?.NewPassword) || request.NewPassword.Length < 8)
            return BadRequest("New password must be at least 8 characters.");
        var cashier = await _db.Cashiers.FindAsync([id], ct);
        if (cashier == null) return NotFound("Cashier not found.");

        cashier.PasswordHash = _hasher.HashPassword(cashier, request.NewPassword);
        cashier.MustChangePassword = true;
        cashier.FailedLoginCount = 0;
        cashier.LockedUntil = null;
        cashier.PermissionVersion++;
        await _db.SaveChangesAsync(ct);
        return Ok();
    }

    // POST /Cashier/Unlock/{id} - release a lockout without touching the password.
    [HttpPost("Unlock/{id}")]
    public async Task<IActionResult> Unlock(int id, CancellationToken ct)
    {
        var cashier = await _db.Cashiers.FindAsync([id], ct);
        if (cashier == null) return NotFound("Cashier not found.");
        cashier.FailedLoginCount = 0;
        cashier.LockedUntil = null;
        await _db.SaveChangesAsync(ct);
        return Ok();
    }

    // POST /Cashier/Deactivate/5 (kept for existing callers; prefer Update with IsActive)
    [HttpPost("Deactivate/{id}")]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        if (id == CurrentCashierId) return BadRequest("You cannot deactivate your own account.");
        var cashier = await _db.Cashiers.FindAsync([id], ct);
        if (cashier == null) return NotFound();
        if (cashier.IsAdmin)
        {
            var otherAdmins = await _db.Cashiers.CountAsync(c => c.IsAdmin && c.IsActive && c.Id != id, ct);
            if (otherAdmins == 0) return BadRequest("Cannot deactivate the last active administrator.");
        }
        cashier.IsActive = false;
        cashier.PermissionVersion++;
        await _db.SaveChangesAsync(ct);
        return Ok();
    }
}
