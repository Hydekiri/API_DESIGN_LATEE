using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.issue.dto;

public class IssueRequest
{
    [Required] public string Description { get; set; } = default!;
    [Required] public string Label { get; set; } = default!;
    public string? AssessmentId { get; set; }
    public string? PracticeId { get; set; }
    [Required] public string LearnerId { get; set; } = default!;
}