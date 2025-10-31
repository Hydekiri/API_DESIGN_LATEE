using System;

namespace api.Endpoints.evaluation.dto;

public class EvaluationResponse
{
    public string Id { get; set; } = default!;
    public int Score { get; set; }
    public int Exp { get; set; }
    public int Duration { get; set; }
    public string? FeedBack { get; set; }
    public DateTime CreatedAt { get; set; }
    public string PracticeId { get; set; } = default!;
}
