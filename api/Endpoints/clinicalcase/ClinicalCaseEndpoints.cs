using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Endpoints
{
    public static class ClinicalCaseEndpoints
    {
        public static RouteGroupBuilder MapClinicalCaseEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", (string id) => Results.Ok($"Clinical Case {id} info"));
            group.MapGet("/clinical_cases", () => Results.Ok("All clinical cases list"));
            group.MapPost("/", () => Results.Created("/clinical_case/123", "Clinical Case created"));
            group.MapPut("/{id}", (string id) => Results.Ok($"Clinical Case {id} updated"));
            group.MapDelete("/{id}", (string id) => Results.Ok($"Clinical Case {id} deleted"));
            group.MapPut("/{id}/toggle_status", (string id) => Results.Ok($"Clinical Case {id} status toggled"));
            return group;
        }
    }
}