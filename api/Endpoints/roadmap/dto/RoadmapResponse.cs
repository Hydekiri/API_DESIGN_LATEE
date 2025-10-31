using System;

namespace api.Endpoints.roadmap.dto;

public class RoadmapResponse
{
    public string Id { get; set; } = default!;
    public int Version { get; set; }
    public string Content { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public string LearnerId { get; set; } = default!;
}