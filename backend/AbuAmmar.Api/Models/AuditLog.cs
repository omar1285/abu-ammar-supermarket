namespace AbuAmmar.Api.Models;

public class AuditLog
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public DateTimeOffset Timestamp { get; set; }

    /// <summary>
    /// Optional structured metadata stored as PostgreSQL jsonb.
    /// Never store passwords, connection strings, or secrets.
    /// </summary>
    public string? Details { get; set; }

    public User? User { get; set; }
}
