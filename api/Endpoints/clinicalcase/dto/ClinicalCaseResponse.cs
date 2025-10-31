namespace api.Endpoints.clinicalcase.dto;

public class ClinicalCaseResponse
{
    public string Id { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public bool Status { get; set; } = default!;
    public String CreatedBy { get; set; } = default!;
}