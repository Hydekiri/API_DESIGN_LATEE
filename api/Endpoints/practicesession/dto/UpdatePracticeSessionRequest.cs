using System;

namespace api.Endpoints.practicesession.dto;

public class UpdatePracticeSessionRequest
{
    public string? Argument { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int? Duration { get; set; }
    public string? FinalDiagnosis { get; set; }
    public bool? IsActive { get; set; }
    public string? LearnerId { get; set; }
    public string? VirtualPatientId { get; set; }
    public string? GuidelineId { get; set; }
}
