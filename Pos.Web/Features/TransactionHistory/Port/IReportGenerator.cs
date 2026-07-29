using Pos.Web.Features.TransactionHistory.Flow;

namespace Pos.Web.Features.TransactionHistory.Port;

public interface IReportGenerator
{
    Task<string> GenerateDailyReportAsync(DailyReport report, CancellationToken ct = default);
}
