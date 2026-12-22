namespace AbuAmmar.Api.Models;

public class TestPayment
{
    public int Id { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string? ExternalReference { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EGP";
    public TestPaymentStatus Status { get; set; } = TestPaymentStatus.Pending;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
