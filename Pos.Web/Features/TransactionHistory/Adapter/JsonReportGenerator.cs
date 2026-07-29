using System.Text.Json;
using Pos.Web.Features.TransactionHistory.Flow;
using Pos.Web.Features.TransactionHistory.Port;

namespace Pos.Web.Features.TransactionHistory.Adapter;

public class JsonReportGenerator : IReportGenerator
{
    public Task<string> GenerateDailyReportAsync(DailyReport report, CancellationToken ct = default)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(report, options);
        return Task.FromResult(json);
    }
}
