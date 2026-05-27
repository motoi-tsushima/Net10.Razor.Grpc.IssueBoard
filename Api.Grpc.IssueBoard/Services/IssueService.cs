using Api.Grpc.IssueBoard.Data;
using Api.Grpc.IssueBoard.Mapping;
using Api.Grpc.IssueBoard.Models;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;

namespace Api.Grpc.IssueBoard.Services;

public class IssueService : global::Api.Grpc.IssueBoard.IssueService.IssueServiceBase
{
    private readonly IssuesDbContext _db;

    public IssueService(IssuesDbContext db)
    {
        _db = db;
    }

    public override async Task<GetIssuesReply> GetIssues(GetIssuesRequest request, ServerCallContext context)
    {
        var issues = await _db.Issues
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        var reply = new GetIssuesReply();
        reply.Issues.AddRange(issues.Select(i => i.ToDto()));
        return reply;
    }

    public override async Task<IssueDto> GetIssue(GetIssueRequest request, ServerCallContext context)
    {
        var issue = await _db.Issues.FindAsync(request.Id)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"Issue {request.Id} not found."));

        return issue.ToDto();
    }

    public override async Task<IssueDto> CreateIssue(CreateIssueRequest request, ServerCallContext context)
    {
        var issue = new Issue
        {
            AuthorName = request.AuthorName,
            CreatedAt = DateTime.UtcNow,
            Category = string.IsNullOrWhiteSpace(request.Category) ? null : request.Category,
            Title = request.Title,
            Description = request.Description,
            Status = 0,
            Resolution = null,
            ResolverName = null,
            ResolvedAt = null,
        };

        _db.Issues.Add(issue);
        await _db.SaveChangesAsync();

        return issue.ToDto();
    }

    public override async Task<IssueDto> UpdateIssue(UpdateIssueRequest request, ServerCallContext context)
    {
        var issue = await _db.Issues.FindAsync(request.Id)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"Issue {request.Id} not found."));

        issue.Category = string.IsNullOrWhiteSpace(request.Category) ? null : request.Category;
        issue.Title = request.Title;
        issue.Description = request.Description;
        issue.Status = request.Status;
        issue.Resolution = string.IsNullOrWhiteSpace(request.Resolution) ? null : request.Resolution;
        issue.ResolverName = string.IsNullOrWhiteSpace(request.ResolverName) ? null : request.ResolverName;
        issue.ResolvedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return issue.ToDto();
    }

    public override async Task<DeleteIssueReply> DeleteIssue(DeleteIssueRequest request, ServerCallContext context)
    {
        var issue = await _db.Issues.FindAsync(request.Id);
        if (issue is null)
        {
            return new DeleteIssueReply { Success = false };
        }

        _db.Issues.Remove(issue);
        await _db.SaveChangesAsync();

        return new DeleteIssueReply { Success = true };
    }
}
