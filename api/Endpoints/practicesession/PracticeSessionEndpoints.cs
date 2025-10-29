using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Endpoints
{
    public static class PracticeSessionEndpoints
    {
        public static RouteGroupBuilder MapPracticeSessionEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", (string id) => Results.Ok($"Practice Session {id}"));
            group.MapGet("/all", () => Results.Ok("All practice sessions"));
            group.MapPost("/", () => Results.Created("/practiceSessions/123", "Created"));
            group.MapPut("/{id}", (string id) => Results.Ok($"Updated {id}"));
            group.MapDelete("/{id}", (string id) => Results.Ok($"Deleted {id}"));
            return group;
        }
    }
}