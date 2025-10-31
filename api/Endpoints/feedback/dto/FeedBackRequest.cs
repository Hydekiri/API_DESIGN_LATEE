using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.feedback.dto;

public class FeedBackRequest
{
    [Required] public string Description { get; set; } = default!;
    [Required] public string LearnerId { get; set; } = default!;
}