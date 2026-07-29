using Pos.Web.Features.TransactionHistory.Core;
using Pos.Web.Features.TransactionHistory.Port;

namespace Pos.Web.Features.TransactionHistory.Flow;

public sealed class GetDailyReportHandler
{
    private readonly ITransactionRecordRepository _repository;

    public GetDailyReportHandler(ITransactionRecordRepository repository)
    {
        _repository = repository;
    }

    public async Task<DailyReport> HandleAsync(GetDailyReportQuery query, CancellationToken ct = default)
    {
        var records = await _repository.GetByDateAsync(query.Date, ct);

        return new DailyReport
        {
            Date = query.Date,
            TotalSales = ReportRules.CalculateDailySales(records, query.Date),
            TotalTransactions = ReportRules.CalculateDailyTransactions(records, query.Date),
            AverageTransactionValue = ReportRules.CalculateAverageTransactionValue(records, query.Date),
            TopProducts = ReportRules.GetTopSellingProducts(records),
            PaymentMethodBreakdown = ReportRules.GetPaymentMethodBreakdown(records)
        };
    }
}
