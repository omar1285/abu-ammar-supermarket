namespace AbuAmmar.Api.Models;

public class SalesReturn
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public decimal RefundedAmount { get; set; }
    public int ProcessedByUserId { get; set; }
    public DateTimeOffset ReturnedAt { get; set; }
    public string? Reason { get; set; }

    public Sale Sale { get; set; } = null!;
    public User ProcessedByUser { get; set; } = null!;
    public ICollection<SalesReturnItem> Items { get; set; } = new List<SalesReturnItem>();
}
