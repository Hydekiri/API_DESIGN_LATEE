namespace api.Endpoints.feedback.dto;

public class FeedBackResponse
{
    public string Id { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public string Description { get; set; } = default!;
    public string LearnerId { get; set; } = default!;
    public string? Reply { get; set; }
}