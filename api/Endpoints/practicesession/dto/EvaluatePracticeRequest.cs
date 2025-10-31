using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.practicesession.dto;

public class EvaluatePracticeRequest
{
    [Required]
    public string PracticeSessionId { get; set; } = default!;
    public string FinalDiagnosis { get; set; } = default!;
    public int? Duration { get; set; }
}
