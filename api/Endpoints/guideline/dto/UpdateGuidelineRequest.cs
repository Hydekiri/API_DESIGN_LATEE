using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.guideline.dto;

public class UpdateGuidelineRequest
{
    public string Description { get; set; } = default!;
    public int Version { get; set; }
}
