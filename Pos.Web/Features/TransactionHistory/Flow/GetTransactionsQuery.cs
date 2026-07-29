namespace Pos.Web.Features.TransactionHistory.Flow;

public record GetTransactionsQuery(
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? SearchTerm = null,
    int Page = 1,
    int PageSize = 20
);
