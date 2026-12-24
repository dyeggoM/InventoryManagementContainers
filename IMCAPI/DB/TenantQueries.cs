using IMCAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;

namespace IMCAPI.DB;

/// <summary>An entity the organization boundary selects by <c>TenantId</c>.</summary>
public interface ITenantScoped
{
    int TenantId { get; }
}

/// <summary>
/// The named replacements for <c>IgnoreQueryFilters()</c>: every call that turns the global query
/// filters off (soft delete <c>IsActive</c> and the organization boundary) must go through one of
/// these, so the query says why it exists. The guard test <c>Testing/TenantQueryGuardTests.cs</c>
/// fails on a bare <c>IgnoreQueryFilters()</c> anywhere else in IMCAPI.
/// </summary>
public static class TenantQueries
{
    /// <summary>
    /// One organization, soft-deleted rows included: the global filters are off, so the
    /// <c>IsActive</c> clause of that filter is not applied either. Use it where the caller must
    /// see deleted rows inside its own organization (cycle guards, uniqueness checks), never as a
    /// default read.
    /// </summary>
    public static IQueryable<T> ForOrganization<T>(this IQueryable<T> query, int tenantId)
        where T : class, ITenantScoped
        => query.IgnoreQueryFilters().Where(row => row.TenantId == tenantId);

    /// <summary>
    /// One organization plus the shared vocabulary (tenant 0), soft-deleted rows included: the
    /// tenant clause of the Constants global filter without its <c>IsActive</c>. Use it where a
    /// walk must cross into tenant 0, the shared catalogue's own hierarchy.
    /// </summary>
    public static IQueryable<T> ForOrganizationIncludingShared<T>(this IQueryable<T> query, int tenantId)
        where T : class, ITenantScoped
        => query.IgnoreQueryFilters().Where(row => row.TenantId == tenantId || row.TenantId == 0);

    /// <summary>
    /// Every organization, nothing re-applied: the seed, the system tasks with no token, and the
    /// readers that re-apply the boundary by hand afterwards (superadmin audit, lookups that
    /// classify a row by its own TenantId). The caller owns the organization clause from here on.
    /// </summary>
    public static IQueryable<T> AcrossOrganizations<T>(this IQueryable<T> query)
        where T : class, ITenantScoped
        => query.IgnoreQueryFilters();
}
