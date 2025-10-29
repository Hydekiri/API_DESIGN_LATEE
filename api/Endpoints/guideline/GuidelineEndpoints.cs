using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Endpoints;

public static class GuidelineEndpoints
{
    public static RouteGroupBuilder MapGuidelineEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/{id}", (string id) => Results.Ok($"Guideline {id}"));
        group.MapGet("/guidelines", () => Results.Ok("All guidelines"));
        group.MapGet("/newest", () => Results.Ok("Newest guideline"));
        group.MapPost("/", () => Results.Created("/guideline/123", "Created"));
        group.MapPut("/{id}", (string id) => Results.Ok($"Updated {id}"));
        group.MapDelete("/{id}", (string id) => Results.Ok($"Deleted {id}"));
        return group;
    }
}
