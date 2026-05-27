using System.ComponentModel.DataAnnotations;
using Api.Grpc.IssueBoard;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Net10.Razor.Grpc.IssueBoard.Pages.Issues;

public class CreateModel : PageModel
{
    private readonly IssueService.IssueServiceClient _client;

    public CreateModel(IssueService.IssueServiceClient client)
    {
        _client = client;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "記入者氏名は必須です。")]
        [MaxLength(50, ErrorMessage = "記入者氏名は50文字以内で入力してください。")]
        [Display(Name = "記入者氏名")]
        public string AuthorName { get; set; } = string.Empty;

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
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var request = new CreateIssueRequest
        {
            AuthorName = Input.AuthorName,
            Category = Input.Category ?? string.Empty,
            Title = Input.Title,
            Description = Input.Description,
        };

        await _client.CreateIssueAsync(request);

        return RedirectToPage("Index");
    }
}
