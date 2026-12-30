using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IMCAPI.DB;

namespace IMCAPI.DB.Entities;

public class IdempotencyRecord : ITenantScoped
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Scope { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string? Body { get; set; }
    public DateTime CreatedAt { get; set; }
}
