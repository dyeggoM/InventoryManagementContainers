using Microsoft.EntityFrameworkCore;

namespace IMCAPI.Services;

public static class AuditActions
{
    public const string Create = "Create";
    public const string Update = "Update";
    public const string Delete = "Delete";
    public const string SoftDelete = "SoftDelete";
    public const string Restore = "Restore";
    public const string RoleChange = "RoleChange";

    public const string Login = "Login";
    public const string LoginFailed = "LoginFailed";
    public const string Logout = "Logout";
    public const string RefreshReuse = "RefreshReuse";
    public const string PasswordReset = "PasswordReset";
    public const string OrganizationSwitch = "OrganizationSwitch";
    public const string ImpersonateStart = "ImpersonateStart";
    public const string ImpersonateEnd = "ImpersonateEnd";

    public const string ItemImport = "ItemImport";
    public const string ArchivePurge = "ArchivePurge";

    public static readonly IReadOnlyList<string> All =
    [
        Create, Update, Delete, SoftDelete, Restore, RoleChange,
        Login, LoginFailed, Logout, RefreshReuse, PasswordReset, OrganizationSwitch,
        ImpersonateStart, ImpersonateEnd, ItemImport, ArchivePurge,
    ];

    public static string? Canonical(string? action)
    {
        if (string.IsNullOrWhiteSpace(action)) return null;
        return All.FirstOrDefault(name => string.Equals(name, action, StringComparison.OrdinalIgnoreCase));
    }

    public static string ForChange(EntityState state, bool isRoleChange, bool isSoftDelete, bool isRestore)
    {
        if (isRoleChange) return RoleChange;
        if (isSoftDelete) return SoftDelete;
        if (isRestore) return Restore;
        return state switch
        {
            EntityState.Added => Create,
            EntityState.Modified => Update,
            EntityState.Deleted => Delete,
            _ => throw new InvalidOperationException("Unexpected entity state.")
        };
    }
}
