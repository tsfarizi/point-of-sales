namespace Pos.Web.Features.TransactionHistory.Core;

public class TransactionRecord
{
    public Guid Id { get; set; }
    public Guid OriginalTransactionId { get; set; }
    public string TransactionNumber { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal AmountPaid { get; set; }
    public decimal ChangeAmount { get; set; }
    public int ItemCount { get; set; }
    public DateTime TransactionDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<TransactionRecordItem> Items { get; set; } = new List<TransactionRecordItem>();
}
