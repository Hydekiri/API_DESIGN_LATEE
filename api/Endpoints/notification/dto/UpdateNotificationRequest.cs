namespace api.Endpoints.notification.dto;

public class UpdateNotificationRequest
{
    public string Description { get; set; } = default!;
    public string Status { get; set; } = default!;
}
