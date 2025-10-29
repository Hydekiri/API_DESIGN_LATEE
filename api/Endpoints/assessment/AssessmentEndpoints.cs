using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Endpoints
{
    public static class AssessmentEndpoints
    {
        public static RouteGroupBuilder MapAssessmentEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", (string id) => Results.Ok($"Assessment {id}"));
            group.MapGet("/all", () => Results.Ok("All assessments"));
            group.MapPost("/", () => Results.Created("/assessments/123", "Created"));
            group.MapPut("/{id}", (string id) => Results.Ok($"Updated {id}"));
            group.MapDelete("/{id}", (string id) => Results.Ok($"Deleted {id}"));
            return group;
        }
    }
}