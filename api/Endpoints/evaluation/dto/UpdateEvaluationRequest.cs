namespace api.Endpoints.evaluation.dto;

public class UpdateEvaluationRequest
{
    public int? Score { get; set; }
    public int? Exp { get; set; }
    public int? Duration { get; set; }
    public string? FeedBack { get; set; }
}
