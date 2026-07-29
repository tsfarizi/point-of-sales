namespace Pos.Web.Features.StockManagement.Core;

public class StockMovement
{
    public Guid Id { get; set; }
    public Guid StockId { get; set; }
    public Stock? Stock { get; set; }
    public MovementType Type { get; set; }
    public int Quantity { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
