namespace api.Endpoints.virtualpatient.dto;

public class UpdateVirtualPatientRequest
{
    public string? VisitReason { get; set; }
    public string? Description { get; set; }
    public string? Symtom { get; set; }
    public string? Behaviors { get; set; }
    public string? MedicalHistory { get; set; }
    public string? ResponsePattern { get; set; }
    public string? ClinicalCaseId { get; set; }
}
