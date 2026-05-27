using Api.Grpc.IssueBoard;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Net10.Razor.Grpc.IssueBoard.Pages.Issues;

public class IndexModel : PageModel
{
    private readonly IssueService.IssueServiceClient _client;

    public IndexModel(IssueService.IssueServiceClient client)
    {
        _client = client;
    }

    public IList<IssueDto> Issues { get; set; } = [];

    public async Task OnGetAsync()
    {
        var reply = await _client.GetIssuesAsync(new GetIssuesRequest());
        Issues = reply.Issues;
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
