using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pos.Web.Features.TransactionHistory.Core;
using Pos.Web.Features.TransactionHistory.Flow;

namespace Pos.Web.Features.TransactionHistory.Pages;

public class TransactionsIndexModel : PageModel
{
    private readonly GetTransactionsHandler _getTransactionsHandler;

    public TransactionsIndexModel(GetTransactionsHandler getTransactionsHandler)
    {
        _getTransactionsHandler = getTransactionsHandler;
    }

    public List<TransactionRecord> Transactions { get; set; } = new();
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    public string? ErrorMessage { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? StartDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? EndDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public int CurrentPage { get; set; } = 1;

    public async Task OnGetAsync()
    {
        CurrentPage = CurrentPage < 1 ? 1 : CurrentPage;

        try
        {
            DateTime? startDate = string.IsNullOrEmpty(StartDate) ? null : DateTime.Parse(StartDate);
            DateTime? endDate = string.IsNullOrEmpty(EndDate) ? null : DateTime.Parse(EndDate);

            var (records, totalCount) = await _getTransactionsHandler.HandleAsync(
                new GetTransactionsQuery(startDate, endDate, SearchTerm, CurrentPage));

            Transactions = records;
            TotalCount = totalCount;
            TotalPages = (int)Math.Ceiling((double)totalCount / 20);
        }
        catch
        {
            ErrorMessage = "Failed to load transactions.";
        }
    }
}
