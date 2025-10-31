using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.roadmap.dto;

public class RoadmapRequest
{
    [Required] public string Content { get; set; } = default!;
    [Required] public string LearnerId { get; set; } = default!;
    public int Version { get; set; } = 1;
}