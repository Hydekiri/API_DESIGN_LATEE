using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.guideline.dto;

public class GuidelineRequest
{
    [Required] public string Description { get; set; } = default!;
}
