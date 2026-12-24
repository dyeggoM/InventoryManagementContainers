using IMCAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;

namespace IMCAPI.DB;

public interface ITenantScoped
{
    int TenantId { get; }
}

public static class TenantQueries
{
    public static IQueryable<T> ForOrganization<T>(this IQueryable<T> query, int tenantId)
        where T : class, ITenantScoped
        => query.IgnoreQueryFilters().Where(row => row.TenantId == tenantId);

    public static IQueryable<T> ForOrganizationIncludingShared<T>(this IQueryable<T> query, int tenantId)
        where T : class, ITenantScoped
        => query.IgnoreQueryFilters().Where(row => row.TenantId == tenantId || row.TenantId == 0);

    public static IQueryable<T> AcrossOrganizations<T>(this IQueryable<T> query)
        where T : class, ITenantScoped
        => query.IgnoreQueryFilters();
}
