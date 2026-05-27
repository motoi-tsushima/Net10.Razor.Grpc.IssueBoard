using System.ComponentModel.DataAnnotations;
using Api.Grpc.IssueBoard;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Net10.Razor.Grpc.IssueBoard.Pages.Issues;

public class EditModel : PageModel
{
    private readonly IssueService.IssueServiceClient _client;

    public EditModel(IssueService.IssueServiceClient client)
    {
        _client = client;
    }

    public string AuthorName { get; set; } = string.Empty;
    public string CreatedAtDisplay { get; set; } = string.Empty;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public List<SelectListItem> StatusItems { get; } =
    [
        new SelectListItem("未着手", "0"),
        new SelectListItem("着手中", "1"),
        new SelectListItem("解決失敗", "2"),
        new SelectListItem("課題確認不能", "3"),
        new SelectListItem("解決済み", "4"),
    ];

    public class InputModel
    {
        public int Id { get; set; }

        [MaxLength(30, ErrorMessage = "カテゴリ名は30文字以内で入力してください。")]
        [Display(Name = "カテゴリ名")]
        public string? Category { get; set; }

        [Required(ErrorMessage = "課題タイトルは必須です。")]
        [MaxLength(100, ErrorMessage = "課題タイトルは100文字以内で入力してください。")]
        [Display(Name = "課題タイトル")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "課題の文面は必須です。")]
        [MaxLength(2000, ErrorMessage = "課題の文面は2000文字以内で入力してください。")]
        [Display(Name = "課題の文面")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "現在の状況は必須です。")]
        [Display(Name = "現在の状況")]
        public int Status { get; set; }

        [MaxLength(2000, ErrorMessage = "解決の文面は2000文字以内で入力してください。")]
        [Display(Name = "解決の文面")]
        public string? Resolution { get; set; }

        [MaxLength(50, ErrorMessage = "解決担当者名は50文字以内で入力してください。")]
        [Display(Name = "解決担当者名")]
        public string? ResolverName { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var issue = await _client.GetIssueAsync(new GetIssueRequest { Id = id });

        AuthorName = issue.AuthorName;
        CreatedAtDisplay = issue.CreatedAt.ToDateTime().ToLocalTime().ToString("yyyy/MM/dd HH:mm:ss");

        Input = new InputModel
        {
            Id = issue.Id,
            Category = issue.Category,
            Title = issue.Title,
            Description = issue.Description,
            Status = issue.Status,
            Resolution = issue.Resolution,
            ResolverName = issue.ResolverName,
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            var issue = await _client.GetIssueAsync(new GetIssueRequest { Id = Input.Id });
            AuthorName = issue.AuthorName;
            CreatedAtDisplay = issue.CreatedAt.ToDateTime().ToLocalTime().ToString("yyyy/MM/dd HH:mm:ss");
            return Page();
        }

        var request = new UpdateIssueRequest
        {
            Id = Input.Id,
            Category = Input.Category ?? string.Empty,
            Title = Input.Title,
            Description = Input.Description,
            Status = Input.Status,
            Resolution = Input.Resolution ?? string.Empty,
            ResolverName = Input.ResolverName ?? string.Empty,
        };

        await _client.UpdateIssueAsync(request);

        return RedirectToPage("Detail", new { id = Input.Id });
    }
}
