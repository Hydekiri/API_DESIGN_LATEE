using api.Endpoints.virtualpatient;
using api.Endpoints.virtualpatient.dto;

namespace api.Endpoints.virtualpatient
{
    public static class VirtualPatientEndpoints
    {
        public static RouteGroupBuilder MapVirtualPatientEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", VirtualPatientHandlers.GetById)
                .WithName("GetVirtualPatient")
                .Produces<VirtualPatientResponse>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("/virtual_patients", VirtualPatientHandlers.List)
                .WithName("ListVirtualPatients")
                .Produces<IEnumerable<VirtualPatientResponse>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapPost("/", VirtualPatientHandlers.Create)
                .WithName("CreateVirtualPatient")
                .Produces<VirtualPatientResponse>(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapPut("/{id}", VirtualPatientHandlers.Update)
                .WithName("UpdateVirtualPatient")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapDelete("/{id}", VirtualPatientHandlers.Delete)
                .WithName("DeleteVirtualPatient")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapPut("/{id}/toggle_status", VirtualPatientHandlers.ToggleStatus)
                .WithName("ToggleVirtualPatientStatus")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status401Unauthorized);

            return group;
        }
    }
}