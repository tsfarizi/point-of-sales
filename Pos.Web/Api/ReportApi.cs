using Pos.Web.Features.TransactionHistory.Core;
using Pos.Web.Features.TransactionHistory.Flow;

namespace Pos.Web.Api;

public static class ReportApi
{
    public static void MapReportApi(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/reports/daily", async (
            DateTime? date,
            GetDailyReportHandler handler) =>
        {
            var reportDate = date ?? DateTime.UtcNow.Date;
            var query = new GetDailyReportQuery(reportDate);
            var report = await handler.HandleAsync(query);
            return Results.Ok(report);
        });

        app.MapGet("/api/reports/transactions", async (
            DateTime? startDate,
            DateTime? endDate,
            string? search,
            int? page,
            int? pageSize,
            GetTransactionsHandler handler) =>
        {
            var query = new GetTransactionsQuery(
                startDate,
                endDate,
                search,
                page ?? 1,
                pageSize ?? 20);

            var (records, totalCount) = await handler.HandleAsync(query);
            var result = records.Select(r => new TransactionRecordResponse(
                r.Id, r.OriginalTransactionId, r.TransactionNumber, r.UserId,
                r.SubTotal, r.TaxAmount, r.TotalAmount, r.PaymentMethod,
                r.AmountPaid, r.ChangeAmount, r.ItemCount, r.TransactionDate, r.CreatedAt));
            return Results.Ok(new
            {
                records = result,
                totalCount,
                page = query.Page,
                pageSize = query.PageSize
            });
        });
    }
}

public record TransactionRecordResponse(
    Guid Id, Guid OriginalTransactionId, string TransactionNumber, Guid UserId,
    decimal SubTotal, decimal TaxAmount, decimal TotalAmount, string PaymentMethod,
    decimal AmountPaid, decimal ChangeAmount, int ItemCount,
    DateTime TransactionDate, DateTime CreatedAt);
