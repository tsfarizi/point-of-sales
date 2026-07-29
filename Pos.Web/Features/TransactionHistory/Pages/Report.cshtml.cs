using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pos.Web.Features.TransactionHistory.Flow;
using Pos.Web.Features.TransactionHistory.Port;

namespace Pos.Web.Features.TransactionHistory.Pages;

public class ReportModel : PageModel
{
    private readonly GetDailyReportHandler _getDailyReportHandler;
    private readonly IReportGenerator _reportGenerator;

    public ReportModel(GetDailyReportHandler getDailyReportHandler, IReportGenerator reportGenerator)
    {
        _getDailyReportHandler = getDailyReportHandler;
        _reportGenerator = reportGenerator;
    }

    public DailyReport? Report { get; set; }
    public string? ErrorMessage { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? ReportDate { get; set; }

    public async Task OnGetAsync()
    {
        await GenerateReportAsync();
    }

    public async Task<IActionResult> OnPostExportAsync()
    {
        await GenerateReportAsync();

        if (Report is null)
            return Page();

        var json = await _reportGenerator.GenerateDailyReportAsync(Report);
        var bytes = Encoding.UTF8.GetBytes(json);
        var fileName = $"daily-report-{Report.Date:yyyy-MM-dd}.json";
        return File(bytes, "application/json", fileName);
    }

    private async Task GenerateReportAsync()
    {
        try
        {
            var date = string.IsNullOrEmpty(ReportDate)
                ? DateTime.Today
                : DateTime.Parse(ReportDate);

            ReportDate = date.ToString("yyyy-MM-dd");
            Report = await _getDailyReportHandler.HandleAsync(new GetDailyReportQuery(date));
        }
        catch
        {
            ErrorMessage = "Failed to generate report.";
        }
    }
}
