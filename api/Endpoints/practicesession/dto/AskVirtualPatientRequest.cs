namespace api.Endpoints.practicesession.dto;

public class AskVirtualPatientRequest
{
    public string PracticeSessionId { get; set; } = default!;
    public string Question { get; set; } = default!;
}
