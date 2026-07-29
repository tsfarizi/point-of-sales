namespace Pos.Web.Features.TransactionHistory.Core;

public static class ReportRules
{
    public static decimal CalculateDailySales(IEnumerable<TransactionRecord> records, DateTime date)
    {
        return records
            .Where(r => r.TransactionDate.Date == date.Date)
            .Sum(r => r.TotalAmount);
    }

    public static int CalculateDailyTransactions(IEnumerable<TransactionRecord> records, DateTime date)
    {
        return records
            .Count(r => r.TransactionDate.Date == date.Date);
    }

    public static decimal CalculateAverageTransactionValue(IEnumerable<TransactionRecord> records, DateTime date)
    {
        var dailyRecords = records
            .Where(r => r.TransactionDate.Date == date.Date)
            .ToList();

        if (dailyRecords.Count == 0)
            return 0;

        return dailyRecords.Average(r => r.TotalAmount);
    }

    public static List<(string Name, int Quantity)> GetTopSellingProducts(IEnumerable<TransactionRecord> records, int count = 5)
    {
        return records
            .SelectMany(r => r.Items)
            .GroupBy(i => i.ProductName)
            .Select(g => (Name: g.Key, Quantity: g.Sum(i => i.Quantity)))
            .OrderByDescending(x => x.Quantity)
            .Take(count)
            .ToList();
    }

    public static Dictionary<string, decimal> GetPaymentMethodBreakdown(IEnumerable<TransactionRecord> records)
    {
        return records
            .GroupBy(r => r.PaymentMethod)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.TotalAmount));
    }
}
