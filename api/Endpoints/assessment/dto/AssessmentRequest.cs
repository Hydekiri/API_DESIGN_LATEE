using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace api.Endpoints.assessment.dto;

public class AssessmentRequest
{
    [Required] public int Duration { get; set; }
    public double? Grade { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public bool IsActive { get; set; } = true;
    public string? FeedBack { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    [Required] public string Tittle { get; set; } = default!;
    public int MaxAttempt { get; set; } = 1;
    public List<QuestionDto> Questions { get; set; } = new List<QuestionDto>();
}
