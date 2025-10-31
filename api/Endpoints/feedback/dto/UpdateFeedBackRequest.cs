using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.feedback.dto;

public class UpdateFeedBackRequest
{
    [Required] public string Reply { get; set; } = default!;
}
