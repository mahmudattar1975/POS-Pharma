using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PharmaApp.DataBase;
using PharmaApp.Entity.Models;
using PharmaApp.Models;
using PharmaApp.Security;

namespace PharmaApp.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<Cashier> _hasher = new();

    public AccountController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public class LoginResponse
    {
        public string Token { get; set; } = default!;
        public int CashierId { get; set; }
        public string Username { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public bool IsAdmin { get; set; }
        public List<string> Roles { get; set; } = new();
        public List<string> Permissions { get; set; } = new();
        public int PermVersion { get; set; }
        public bool MustChangePassword { get; set; }
        public string? BranchId { get; set; }
        public string? CompanyId { get; set; }
    }

    // POST /Account/Login - returns a v2 JWT for the React frontend to attach as
    // "Authorization: Bearer <token>" on every subsequent request. Token v2 carries the
    // role codes, effective permission snapshot, PermissionVersion and the tenant claims
    // (companyId/branchId) the React server's tenant guard requires. The branch comes
    // from the request body when supplied, else this terminal's configured BranchId,
    // else the user's default branch; when a branch is resolved the user must be
    // assigned to it (cashier_branches) or the login is refused. Five failed passwords
    // lock the account for 15 minutes (PermissionService constants).
    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model?.Username) || string.IsNullOrWhiteSpace(model?.Password))
            return BadRequest("Username and password are required.");

        var cashier = await _db.Cashiers
            .Include(c => c.Roles).ThenInclude(r => r.Role)
            .Include(c => c.Branches)
            .FirstOrDefaultAsync(c => c.Username == model.Username && c.IsActive);

        // Same error for "no such user" and "wrong password" - don't reveal which one it was.
        if (cashier == null ||
            _hasher.VerifyHashedPassword(cashier, cashier.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
        {
            if (cashier != null)
            {
                cashier.FailedLoginCount++;
                if (cashier.FailedLoginCount >= PermissionService.MaxFailedLogins)
                    cashier.LockedUntil = DateTime.UtcNow.Add(PermissionService.LockoutDuration);
                await _db.SaveChangesAsync();
            }
            return Unauthorized(new { message = "Invalid username or password." });
        }

        if (cashier.LockedUntil != null && cashier.LockedUntil > DateTime.UtcNow)
            return Unauthorized(new { message = "This account is temporarily locked. Try again later." });

        var requestedBranchId = !string.IsNullOrWhiteSpace(model.BranchId) ? model.BranchId.Trim() : _config["BranchId"];
        string? branchId = null;
        string companyId = PermissionService.DefaultCompanyId;
        if (!string.IsNullOrWhiteSpace(requestedBranchId))
        {
            var branch = await _db.Branches.FirstOrDefaultAsync(b => b.Id == requestedBranchId.Trim());
            if (branch == null)
                return BadRequest("Unknown branch for this terminal.");
            branchId = branch.Id;
            companyId = branch.CompanyId;
            var assigned = cashier.Branches.Any(b => b.BranchId == branchId && b.CompanyId == companyId);
            if (!assigned && cashier.DefaultBranchId != branchId)
                return StatusCode(403, new { message = "This user is not assigned to this branch." });
        }
        else
        {
            branchId = cashier.DefaultBranchId;
            companyId = await PermissionService.CompanyForBranchAsync(_db, branchId) ?? PermissionService.DefaultCompanyId;
        }

        cashier.FailedLoginCount = 0;
        cashier.LockedUntil = null;
        cashier.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var roles = await PermissionService.RoleCodesAsync(_db, cashier.Id, companyId);
        var permissions = await PermissionService.EffectivePermissionsAsync(_db, cashier, companyId);
        var token = IssueToken(cashier, roles, permissions, companyId, branchId);

        return Ok(new LoginResponse
        {
            Token = token,
            CashierId = cashier.Id,
            Username = cashier.Username,
            FullName = cashier.FullName,
            IsAdmin = cashier.IsAdmin,
            Roles = roles,
            Permissions = permissions.OrderBy(p => p).ToList(),
            PermVersion = cashier.PermissionVersion,
            MustChangePassword = cashier.MustChangePassword,
            BranchId = branchId,
            CompanyId = companyId,
        });
    }

    private string IssueToken(Cashier cashier, List<string> roles, HashSet<string> permissions, string companyId, string? branchId)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, cashier.Id.ToString()),
            new Claim(ClaimTypes.Name, cashier.FullName),
            new Claim("isAdmin", cashier.IsAdmin.ToString()),
            new Claim("roles", string.Join(",", roles)),
            new Claim("perms", string.Join(",", permissions.OrderBy(p => p))),
            new Claim("permVer", cashier.PermissionVersion.ToString()),
            new Claim("companyId", companyId),
        };
        if (!string.IsNullOrWhiteSpace(branchId)) claims.Add(new Claim("branchId", branchId));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(12), // long enough to cover a full shift
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
