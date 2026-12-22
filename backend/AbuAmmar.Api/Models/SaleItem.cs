namespace AbuAmmar.Api.Models;

public class SaleItem
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }

    /// <summary>
    /// Snapshot of the selling price at the time of sale (numeric(18,2)).
    /// </summary>
    public decimal UnitSellingPrice { get; set; }

    /// <summary>
    /// Snapshot of the Weighted Average Cost at the time of sale (numeric(18,4)).
    /// </summary>
    public decimal UnitCostBasis { get; set; }

    public Sale Sale { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    public ICollection<SalesReturnItem> ReturnItems { get; set; } = new List<SalesReturnItem>();
}
