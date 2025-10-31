using System;
using System.Collections.Generic;

namespace api.Endpoints.question.dto;

public class QuestionResponse
{
    public string Id { get; set; } = default!;
    public string Question { get; set; } = default!;
    public string Answer { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public List<string> QuestionOptions { get; set; } = new List<string>();
}
