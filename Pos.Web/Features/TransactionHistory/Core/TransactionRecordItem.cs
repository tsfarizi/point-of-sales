namespace Pos.Web.Features.TransactionHistory.Core;

public class TransactionRecordItem
{
    public Guid Id { get; set; }
    public Guid TransactionRecordId { get; set; }
    public TransactionRecord? TransactionRecord { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSku { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}
