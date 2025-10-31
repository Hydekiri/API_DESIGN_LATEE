using System;

namespace api.Endpoints.guideline.dto;

public class GuidelineResponse
{
    public string Id { get; set; } = default!;
    public string Description { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int Version { get; set; }
}
