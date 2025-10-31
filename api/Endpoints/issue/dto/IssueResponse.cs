namespace api.Endpoints.issue.dto;

public class IssueResponse
{
    public string Id { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public string Description { get; set; } = default!;
    public string Label { get; set; } = default!;
    public string? AssessmentId { get; set; }
    public string? PracticeId { get; set; }
    public string LearnerId { get; set; } = default!;
    public bool Resolved { get; set; }
    public string? ResolvedBy { get; set; }
    public string? ResolutionFeedback { get; set; }
}