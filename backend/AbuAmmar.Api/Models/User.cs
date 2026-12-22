namespace AbuAmmar.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public ICollection<SalesReturn> ProcessedReturns { get; set; } = new List<SalesReturn>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
