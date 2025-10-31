using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.clinicalcase.dto;

public class ClinicalCaseRequest
{
    [Required] public string Title { get; set; } = default!;
    [Required] public string Description { get; set; } = default!;
    public string Type { get; set; } = default!;
    [Required] public bool Status { get; set; } = default!;
    [Required] public string CreatedBy { get; set; } = default!;
}