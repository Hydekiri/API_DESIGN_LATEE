using System.Collections.Generic;

namespace api.Endpoints.question.dto;

public class UpdateQuestionRequest
{
    public string? Question { get; set; }
    public string? Answer { get; set; }
    public List<string>? QuestionOptions { get; set; }
}
