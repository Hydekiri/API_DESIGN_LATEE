using System.Collections.Generic;

namespace api.Endpoints.assessment.dto;

public class UpdateAssessmentRequest
{
    public int? Duration { get; set; }
    public double? Grade { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public bool? IsActive { get; set; }
    public string? FeedBack { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? Tittle { get; set; }
    public int? MaxAttempt { get; set; }
    public List<QuestionDto>? Questions { get; set; }
}
