using System;
using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.practicesession.dto;

public class StartPracticeRequest
{
    public string Argument { get; set; } = default!;
    [Required] public string LearnerId { get; set; } = default!;
    [Required] public string VirtualPatientId { get; set; } = default!;
}