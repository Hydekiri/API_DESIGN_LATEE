using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.evaluation.dto;

public class EvaluationRequest
{
    [Required] public int Score { get; set; }
    public int Exp { get; set; }
    public int Duration { get; set; }
    [Required] public string FeedBack { get; set; } = default!;
    [Required] public string PracticeId { get; set; } = default!;
}