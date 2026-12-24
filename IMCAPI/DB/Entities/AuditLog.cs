namespace IMCAPI.DB.Entities;

public sealed class AuditLog : ITenantScoped
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public DateTime TimestampUtc { get; set; }
    public string? ActorUserId { get; set; }
    public string? ActorEmail { get; set; }
    public string? ImpersonatedUserId { get; set; }

    /// <summary>The borrow a write happened under, if any: pairs the row with ImpersonateStart/End.</summary>
    public string? ImpersonationSessionId { get; set; }
    public string Action { get; set; } = "";
    public string? Entity { get; set; }
    public string? EntityId { get; set; }
    public string? BeforeJson { get; set; }
    public string? AfterJson { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? RequestId { get; set; }
}
