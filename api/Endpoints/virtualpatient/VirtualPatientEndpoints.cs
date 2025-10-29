using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Endpoints
{
    public static class VirtualPatientEndpoints
    {
        public static RouteGroupBuilder MapVirtualPatientEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", (string id) => Results.Ok($"Virtual Patient {id} info"));
            group.MapGet("/virtual_patients", () => Results.Ok("All virtual patients list"));
            group.MapPost("/", () => Results.Created("/virtual_patient/123", "Virtual Patient created"));
            group.MapPut("/{id}", (string id) => Results.Ok($"Virtual Patient {id} updated"));
            group.MapDelete("/{id}", (string id) => Results.Ok($"Virtual Patient {id} deleted"));
            group.MapPut("/{id}/toggle_status", (string id) => Results.Ok($"Virtual Patient {id} status toggled"));
            return group;
        }
    }
}