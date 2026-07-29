namespace Pos.Web.Features.TransactionHistory.Flow;

public class DailyReport
{
    public DateTime Date { get; set; }
    public decimal TotalSales { get; set; }
    public int TotalTransactions { get; set; }
    public decimal AverageTransactionValue { get; set; }
    public List<(string ProductName, int Quantity)> TopProducts { get; set; } = new();
    public Dictionary<string, decimal> PaymentMethodBreakdown { get; set; } = new();
}
