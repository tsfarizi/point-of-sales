namespace Pos.Web.Features.PointOfSale.Core;

public static class POSRules
{
    private const decimal TaxRate = 0.11m;
    private const int MaxQuantity = 999;

    public static decimal CalculateSubTotal(IEnumerable<TransactionItem> items)
    {
        return items.Sum(i => i.TotalPrice);
    }

    public static decimal CalculateTax(decimal subTotal, decimal taxRate = TaxRate)
    {
        return Math.Round(subTotal * taxRate, 2);
    }

    public static decimal CalculateTotal(decimal subTotal, decimal taxAmount)
    {
        return subTotal + taxAmount;
    }

    public static decimal CalculateChange(decimal amountPaid, decimal total)
    {
        if (amountPaid < total)
            return 0;
        return amountPaid - total;
    }

    public static bool IsValidPayment(decimal amountPaid, decimal total)
    {
        return amountPaid >= total;
    }

    public static string GenerateTransactionNumber()
    {
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        var timePart = DateTime.UtcNow.ToString("HHmmss");
        var uniquePart = Guid.NewGuid().ToString("N")[..6].ToUpper();
        return $"TRX-{datePart}-{timePart}-{uniquePart}";
    }

    public static bool CanCompleteTransaction(Transaction transaction)
    {
        if (transaction.Items.Count == 0)
            return false;

        if (transaction.Status != TransactionStatus.Pending)
            return false;

        if (!IsValidPayment(transaction.AmountPaid, transaction.TotalAmount))
            return false;

        return true;
    }

    public static bool IsValidQuantity(int quantity)
    {
        return quantity > 0 && quantity <= MaxQuantity;
    }
}
