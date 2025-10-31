using System;
using System.Collections.Generic;

namespace api.Endpoints.assessment.dto;

public class AssessmentResponse
{
    public string Id { get; set; } = default!;
    public int Duration { get; set; }
    public double? Grade { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public bool IsActive { get; set; }
    public string? FeedBack { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string Tittle { get; set; } = default!;
    public int MaxAttempt { get; set; }
    public List<QuestionDto> Questions { get; set; } = new List<QuestionDto>();
}
