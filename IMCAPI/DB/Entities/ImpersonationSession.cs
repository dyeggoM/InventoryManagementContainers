namespace IMCAPI.DB.Entities;

public sealed class ImpersonationSession : ITenantScoped
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public int TenantId { get; set; }

    public string ActorUserId { get; set; } = string.Empty;
    public string? ActorEmail { get; set; }

    public string TargetRole { get; set; } = string.Empty;

    public DateTime StartedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }

    public DateTime? EndedAtUtc { get; set; }

    public string? EndedBy { get; set; }
}
