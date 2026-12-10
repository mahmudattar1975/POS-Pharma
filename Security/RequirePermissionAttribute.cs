using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PharmaApp.DataBase;

namespace PharmaApp.Security;

// Authorization filter: the caller must effectively hold the named permission
// (PermissionService: admins bypass transitionally, otherwise role grants plus direct
// allows minus direct denies, scoped to the token's company). UI hiding is cosmetic;
// this filter is the enforcement point on the dotnet-pos side.
public sealed class RequirePermissionAttribute : Attribute, IAsyncAuthorizationFilter
{
    private readonly string _permissionCode;

    public RequirePermissionAttribute(string permissionCode)
    {
        _permissionCode = permissionCode;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var ct = CancellationToken.None;
        var user = context.HttpContext.User;
        if (user.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        if (!int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var cashierId))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        var cashier = await db.Cashiers.FindAsync([cashierId], ct);
        if (cashier == null || !cashier.IsActive)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var companyId = user.FindFirstValue("companyId") ?? PermissionService.DefaultCompanyId;
        var effective = await PermissionService.EffectivePermissionsAsync(db, cashier, companyId, ct);
        if (!effective.Contains(_permissionCode))
        {
            context.Result = new ObjectResult(new { message = $"Missing permission: {_permissionCode}." }) { StatusCode = 403 };
        }
    }
}
