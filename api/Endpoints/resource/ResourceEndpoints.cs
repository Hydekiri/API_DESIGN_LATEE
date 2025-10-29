using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Endpoints
{
    public static class ResourceEndpoints
    {
        public static RouteGroupBuilder MapResourceEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", (string id) => Results.Ok($"Resource {id}"));
            group.MapGet("/all", () => Results.Ok("All resources"));
            group.MapPost("/", () => Results.Created("/resources/123", "Created"));
            group.MapPut("/{id}", (string id) => Results.Ok($"Updated {id}"));
            group.MapDelete("/{id}", (string id) => Results.Ok($"Deleted {id}"));
            return group;
        }
    }
}