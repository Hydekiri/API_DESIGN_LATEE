using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.clinicalcase.dto;

public class UpdateClinicalCaseRequest
{
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string Type { get; set; } = default!;
    public bool Status { get; set; } = default!;
}