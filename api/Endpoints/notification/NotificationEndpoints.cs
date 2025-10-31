using api.Endpoints.notification;
using api.Endpoints.notification.dto;

namespace api.Endpoints
{
    public static class NotificationEndpoints
    {
        public static RouteGroupBuilder MapNotificationEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", NotificationHandlers.GetById)
                .WithName("GetNotification")
                .Produces<NotificationResponse>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("/notifications", NotificationHandlers.List)
                .WithName("ListNotifications")
                .Produces<IEnumerable<NotificationResponse>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapPost("/", NotificationHandlers.Create)
                .WithName("CreateNotification")
                .Produces<NotificationResponse>(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapPut("/{id}", NotificationHandlers.Update)
                .WithName("UpdateNotification")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapPut("/notification/seen/{id}", NotificationHandlers.SeenNotification)
                .WithName("SetNotificationStatus")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapPut("/notifications/seen/user/{id}", NotificationHandlers.MarkAllSeen)
                .WithName("MarkAllNotificationsSeen")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapDelete("/{id}", NotificationHandlers.Delete)
                .WithName("DeleteNotification")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);

            return group;
        }
    }
}