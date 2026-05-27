using Api.Grpc.IssueBoard;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Net10.Razor.Grpc.IssueBoard.Pages.Issues;

public class DetailModel : PageModel
{
    private readonly IssueService.IssueServiceClient _client;

    public DetailModel(IssueService.IssueServiceClient client)
    {
        _client = client;
    }

    public IssueDto Issue { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Issue = await _client.GetIssueAsync(new GetIssueRequest { Id = id });
        return Page();
    }

    public static string GetStatusName(int status) => status switch
    {
        0 => "未着手",
        1 => "着手中",
        2 => "解決失敗",
        3 => "課題確認不能",
        4 => "解決済み",
        _ => "不明",
    };
}
