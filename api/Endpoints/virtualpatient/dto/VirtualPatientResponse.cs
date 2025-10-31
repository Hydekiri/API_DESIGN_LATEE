using System;

namespace api.Endpoints.virtualpatient.dto;

public class VirtualPatientResponse
{
    public string Id { get; set; } = default!;
    public string VisitReason { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string Symtom { get; set; } = default!;
    public string Behaviors { get; set; } = default!;
    public string MedicalHistory { get; set; } = default!;
    public string ResponsePattern { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string ClinicalCaseId { get; set; } = default!;
}
