using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Endpoints
{
    public static class UserEndpoints
    {
        public static RouteGroupBuilder MapUserEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", (string id) => Results.Ok($"User {id} info"));
            group.MapGet("/users", () => Results.Ok("All users list"));
            group.MapPost("/", () => Results.Created("/user/123", "User created"));
            group.MapPut("/{id}", (string id) => Results.Ok($"User {id} updated"));
            group.MapDelete("/{id}", (string id) => Results.Ok($"User {id} deleted"));
            group.MapPut("/{id}/toggle_status", (string id) => Results.Ok($"User {id} status toggled"));
            return group;
        }
    }
}