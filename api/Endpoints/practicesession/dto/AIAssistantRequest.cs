namespace api.Endpoints.practicesession.dto;

public class AIAssistantRequest
{
    public string PracticeSessionId { get; set; } = default!;
    public string Query { get; set; } = default!;
}
