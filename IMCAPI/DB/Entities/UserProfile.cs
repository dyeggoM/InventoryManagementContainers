namespace IMCAPI.DB.Entities;

public sealed class UserProfile
{
    public string UserId { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public DateTime? LastAccessUtc { get; set; }
}
