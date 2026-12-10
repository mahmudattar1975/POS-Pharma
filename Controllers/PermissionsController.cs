using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaApp.DataBase;
using PharmaApp.Security;

namespace PharmaApp.Controllers;

// Permission catalogue read (RBAC Phase 2): the seeded module.action list the
// Settings > Users & Roles matrix is built from. Gated like role administration.
[RequirePermission("admin.roles.manage")]
[Route("Permissions")]
public class PermissionsController : Controller
{
    private readonly AppDbContext _db;

    public PermissionsController(AppDbContext db)
    {
        _db = db;
    }

    public class PermissionResponse
    {
        public string Code { get; set; } = default!;
        public string Module { get; set; } = default!;
        public string NameEn { get; set; } = default!;
        public string? NameAr { get; set; }
    }

    // GET /Permissions
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var rows = await _db.Permissions
            .OrderBy(p => p.Module)
            .ThenBy(p => p.Code)
            .Select(p => new PermissionResponse { Code = p.Code, Module = p.Module, NameEn = p.NameEn, NameAr = p.NameAr })
            .ToListAsync(ct);
        return Ok(rows);
    }
}
