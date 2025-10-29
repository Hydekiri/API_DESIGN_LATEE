using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Endpoints
{
    public static class CriteriaEndpoints
    {
        public static RouteGroupBuilder MapCriteriaEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", (string id) => Results.Ok($"Criteria {id}"));
            group.MapGet("/criteria", () => Results.Ok("All criteria"));
            group.MapGet("/newest", () => Results.Ok("Newest criteria"));
            group.MapPost("/", () => Results.Created("/criteria/123", "Created"));
            group.MapPut("/{id}", (string id) => Results.Ok($"Updated {id}"));
            group.MapDelete("/{id}", (string id) => Results.Ok($"Deleted {id}"));
            return group;
        }
    }
}