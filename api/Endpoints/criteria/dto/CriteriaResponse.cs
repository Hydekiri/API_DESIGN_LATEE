using System;

namespace api.Endpoints.criteria.dto;

public class CriteriaResponse
{
    public string Id { get; set; } = default!;
    public string Description { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int Version { get; set; }
}