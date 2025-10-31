using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.virtualpatient.dto;

public class VirtualPatientRequest
{
    [Required] public string VisitReason { get; set; } = default!;
    [Required] public string Description { get; set; } = default!;
    [Required] public string Symtom { get; set; } = default!;
    public string Behaviors { get; set; } = default!;
    public string MedicalHistory { get; set; } = default!;
    public string ResponsePattern { get; set; } = default!;
    [Required] public string ClinicalCaseId { get; set; } = default!;
}