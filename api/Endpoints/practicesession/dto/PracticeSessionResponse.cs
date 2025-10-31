using System;

namespace api.Endpoints.practicesession.dto;

public class PracticeSessionResponse
{
    public string Id { get; set; } = default!;
    public string Argument { get; set; } = default!;
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int? Duration { get; set; }
    public string? FinalDiagnosis { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string LearnerId { get; set; } = default!;
    public string VirtualPatientId { get; set; } = default!;
    public string GuidelineId { get; set; } = default!;
}
