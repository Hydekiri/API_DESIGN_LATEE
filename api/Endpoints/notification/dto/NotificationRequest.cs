using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.notification.dto;

public class NotificationRequest
{
    [Required] public string Description { get; set; } = default!;
    [Required] public string Status { get; set; } = default!;
    [Required] public string SenderId { get; set; } = default!;
    [Required] public string ReceiverId { get; set; } = default!;
}