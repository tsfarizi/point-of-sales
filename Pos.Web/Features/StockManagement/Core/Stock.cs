namespace Pos.Web.Features.StockManagement.Core;

public class Stock
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public int MinimumQuantity { get; set; } = 0;
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}
