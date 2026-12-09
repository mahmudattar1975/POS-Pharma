using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace PharmaApp.DataBase;

// Stamps CreatedBy/UpdatedBy (shadow properties configured for every entity in
// AppDbContext) from the verified JWT identity on every SaveChanges: added rows get
// CreatedBy only (UpdatedBy stays NULL until the first modification), modified rows get
// UpdatedBy. Mirrors the React server's Prisma extension; raw-SQL writers
// on either side stamp explicitly. Background work without an HTTP context stamps 'system'.
// AccountController issues ClaimTypes.Name = FullName, so that is what lands in the columns.
public sealed class AuditSaveChangesInterceptor(IHttpContextAccessor httpContextAccessor) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Stamp(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Stamp(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void Stamp(DbContext? context)
    {
        if (context is null) return;
        var actor = Actor();
        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added)
            {
                SetIfPresent(entry, "CreatedBy", actor, onlyWhenNull: true);
            }
            else if (entry.State == EntityState.Modified)
            {
                SetIfPresent(entry, "UpdatedBy", actor, onlyWhenNull: false);
            }
        }
    }

    private string Actor()
    {
        var user = httpContextAccessor.HttpContext?.User;
        var name = user?.FindFirstValue(ClaimTypes.Name) ?? user?.FindFirstValue(ClaimTypes.NameIdentifier);
        return string.IsNullOrWhiteSpace(name) ? "system" : name;
    }

    private static void SetIfPresent(EntityEntry entry, string propertyName, string value, bool onlyWhenNull)
    {
        try
        {
            var property = entry.Property(propertyName);
            if (onlyWhenNull && property.CurrentValue is not null) return;
            property.CurrentValue = value;
        }
        catch (InvalidOperationException)
        {
            // Entity has no such (shadow) property - nothing to stamp.
        }
    }
}
