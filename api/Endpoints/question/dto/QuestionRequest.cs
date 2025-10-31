using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace api.Endpoints.question.dto;

public class QuestionRequest
{
    [Required] public string Question { get; set; } = default!;
    [Required] public string Answer { get; set; } = default!;
    public List<string> QuestionOptions { get; set; } = new List<string>();
}
