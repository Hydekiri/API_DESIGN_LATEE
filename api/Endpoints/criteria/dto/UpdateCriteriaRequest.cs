using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.criteria.dto;

public class UpdateCriteriaRequest
{
    public string Description { get; set; } = default!;
    public int Version { get; set; }
}