using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Endpoints
{
    public static class NotificationEndpoints
    {
        public static RouteGroupBuilder MapNotificationEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", (string id) => Results.Ok($"Notification {id}"));
            group.MapGet("/all", () => Results.Ok("All notifications"));
            group.MapPost("/", () => Results.Created("/notifications/123", "Created"));
            group.MapPut("/{id}", (string id) => Results.Ok($"Updated {id}"));
            group.MapDelete("/{id}", (string id) => Results.Ok($"Deleted {id}"));
            return group;
        }
    }
}