using System;
using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.practicesession.dto;

public class PracticeSessionRequest
{
    public string Argument { get; set; } = default!;
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int? Duration { get; set; }
    public string? FinalDiagnosis { get; set; }
    public bool IsActive { get; set; }
    [Required] public DateTime CreatedAt { get; set; }
    public string LearnerId { get; set; } = default!;
    [Required] public string VirtualPatientId { get; set; } = default!;
    [Required] public string GuidelineId { get; set; } = default!;
}