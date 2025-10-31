using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.criteria.dto;

public class CriteriaRequest
{
    [Required] public string Description { get; set; } = default!;
}