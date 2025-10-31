using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.issue.dto;

public class ResolveIssueRequest
{
    [Required] public string IssueId { get; set; } = default!;
    [Required] public string ExpertId { get; set; } = default!;
    [Required] public string Feedback { get; set; } = default!;
}