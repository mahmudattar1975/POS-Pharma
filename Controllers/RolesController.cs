using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaApp.DataBase;
using PharmaApp.Entity.Models;
using PharmaApp.Security;

namespace PharmaApp.Controllers;

// Role administration (RBAC Phase 2). System roles (seeded: ADMIN, PHARMACIST, ...)
// cannot be deleted, deactivated or re-permissioned - their matrix is code-seeded and
// pinned; custom roles are fully editable. Every permission change bumps the
// PermissionVersion of every assigned user so existing JWTs lose effect immediately.
[RequirePermission("admin.roles.manage")]
[Route("Roles")]
public class RolesController : Controller
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public RolesController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public class RoleResponse
    {
        public int Id { get; set; }
        public string Code { get; set; } = default!;
        public string NameEn { get; set; } = default!;
        public string NameAr { get; set; } = default!;
        public string? Description { get; set; }
        public bool IsSystem { get; set; }
        public bool IsActive { get; set; }
        public List<string> Permissions { get; set; } = new();
        public int UserCount { get; set; }
    }

    public class CreateRoleRequest
    {
        public string Code { get; set; } = default!;
        public string NameEn { get; set; } = default!;
        public string NameAr { get; set; } = default!;
        public string? Description { get; set; }
        public List<string>? Permissions { get; set; }
    }

    public class UpdateRoleRequest
    {
        public string? NameEn { get; set; }
        public string? NameAr { get; set; }
        public string? Description { get; set; }
        public bool? IsActive { get; set; }
    }

    public class SetPermissionsRequest
    {
        public List<string> Codes { get; set; } = new();
    }

    private async Task<string> ResolveCompanyIdAsync(CancellationToken ct)
    {
        var fromClaim = User.FindFirstValue("companyId");
        if (!string.IsNullOrWhiteSpace(fromClaim)) return fromClaim;
        var fromBranch = await PermissionService.CompanyForBranchAsync(_db, _config["BranchId"], ct);
        return fromBranch ?? PermissionService.DefaultCompanyId;
    }

    private static RoleResponse ToResponse(Role role, int userCount) => new()
    {
        Id = role.Id,
        Code = role.Code,
        NameEn = role.NameEn,
        NameAr = role.NameAr,
        Description = role.Description,
        IsSystem = role.IsSystem,
        IsActive = role.IsActive,
        Permissions = role.Permissions.Select(p => p.PermissionCode).OrderBy(c => c).ToList(),
        UserCount = userCount,
    };

    // GET /Roles - roles of the caller's company with their permission matrix and user counts.
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var companyId = await ResolveCompanyIdAsync(ct);
        var roles = await _db.Roles
            .Where(r => r.CompanyId == companyId)
            .Include(r => r.Permissions)
            .OrderBy(r => r.Code)
            .ToListAsync(ct);
        var counts = await _db.CashierRoles
            .Where(cr => cr.Role!.CompanyId == companyId)
            .GroupBy(cr => cr.RoleId)
            .Select(g => new { RoleId = g.Key, Count = g.Count() })
            .ToListAsync(ct);
        var countByRole = counts.ToDictionary(x => x.RoleId, x => x.Count);
        return Ok(roles.Select(r => ToResponse(r, countByRole.GetValueOrDefault(r.Id))).ToList());
    }

    // POST /Roles/Create
    [HttpPost("Create")]
    public async Task<IActionResult> Create([FromBody] CreateRoleRequest request, CancellationToken ct)
    {
        var code = request?.Code?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!IsValidCode(code)) return BadRequest("Role code must start with a letter and use only letters, digits and underscores.");
        if (string.IsNullOrWhiteSpace(request.NameEn) || string.IsNullOrWhiteSpace(request.NameAr))
            return BadRequest("Both English and Arabic role names are required.");

        var companyId = await ResolveCompanyIdAsync(ct);
        if (await _db.Roles.AnyAsync(r => r.CompanyId == companyId && r.Code == code, ct))
            return BadRequest("A role with this code already exists in this company.");

        var codes = await ValidatePermissionCodes(request.Permissions, ct);
        if (codes == null) return BadRequest("Unknown permission code in the request.");

        var role = new Role
        {
            CompanyId = companyId,
            Code = code,
            NameEn = request.NameEn.Trim(),
            NameAr = request.NameAr.Trim(),
            Description = request.Description?.Trim(),
            IsSystem = false,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        foreach (var permissionCode in codes) role.Permissions.Add(new RolePermission { PermissionCode = permissionCode });
        _db.Roles.Add(role);
        await _db.SaveChangesAsync(ct);
        return Ok(ToResponse(role, 0));
    }

    // PUT /Roles/Update/{id} - names/description/active flag (system roles keep their matrix).
    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRoleRequest request, CancellationToken ct)
    {
        var companyId = await ResolveCompanyIdAsync(ct);
        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId, ct);
        if (role == null) return NotFound("Role not found.");
        if (request?.IsActive == false && role.IsSystem)
            return BadRequest("System roles cannot be deactivated.");

        if (!string.IsNullOrWhiteSpace(request?.NameEn)) role.NameEn = request.NameEn.Trim();
        if (!string.IsNullOrWhiteSpace(request?.NameAr)) role.NameAr = request.NameAr.Trim();
        if (request?.Description != null) role.Description = request.Description.Trim();
        if (request?.IsActive != null) role.IsActive = request.IsActive.Value;
        role.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        var userCount = await _db.CashierRoles.CountAsync(cr => cr.RoleId == role.Id, ct);
        return Ok(ToResponse(role, userCount));
    }

    // PUT /Roles/SetPermissions/{id} - replace a custom role's matrix; bumps every member's
    // PermissionVersion so their current JWTs stop passing requirePermission checks.
    [HttpPut("SetPermissions/{id}")]
    public async Task<IActionResult> SetPermissions(int id, [FromBody] SetPermissionsRequest request, CancellationToken ct)
    {
        var companyId = await ResolveCompanyIdAsync(ct);
        var role = await _db.Roles
            .Include(r => r.Permissions)
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId, ct);
        if (role == null) return NotFound("Role not found.");
        if (role.IsSystem) return BadRequest("System role permissions are fixed by the seed matrix.");

        var codes = await ValidatePermissionCodes(request?.Codes, ct);
        if (codes == null) return BadRequest("Unknown permission code in the request.");

        role.Permissions.Clear();
        foreach (var code in codes) role.Permissions.Add(new RolePermission { PermissionCode = code });
        role.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        var memberIds = await _db.CashierRoles.Where(cr => cr.RoleId == role.Id).Select(cr => cr.CashierId).ToListAsync(ct);
        await PermissionService.BumpPermissionVersionAsync(_db, memberIds, ct);
        return Ok(ToResponse(role, memberIds.Count));
    }

    // POST /Roles/Delete/{id} - custom roles only, and only while nobody holds them.
    [HttpPost("Delete/{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var companyId = await ResolveCompanyIdAsync(ct);
        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId, ct);
        if (role == null) return NotFound("Role not found.");
        if (role.IsSystem) return BadRequest("System roles cannot be deleted.");
        if (await _db.CashierRoles.AnyAsync(cr => cr.RoleId == id, ct))
            return Conflict("Users still hold this role; unassign them first.");

        _db.Roles.Remove(role);
        await _db.SaveChangesAsync(ct);
        return Ok();
    }

    private async Task<List<string>?> ValidatePermissionCodes(List<string>? codes, CancellationToken ct)
    {
        var distinct = (codes ?? new List<string>())
            .Select(c => c?.Trim().ToLowerInvariant())
            .Where(c => !string.IsNullOrEmpty(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(c => c!)
            .ToList();
        if (distinct.Count == 0) return distinct;
        var known = await _db.Permissions
            .Where(p => distinct.Contains(p.Code.ToLower()))
            .Select(p => p.Code)
            .ToListAsync(ct);
        return known.Count == distinct.Count ? known : null;
    }

    private static bool IsValidCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code) || code.Length > 50) return false;
        if (!char.IsLetter(code[0])) return false;
        return code.All(c => char.IsLetterOrDigit(c) || c == '_');
    }
}
