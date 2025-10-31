using api.Endpoints.clinicalcase;
using api.Endpoints.clinicalcase.dto;

namespace api.Endpoints.clinicalcase
{
    public static class ClinicalCaseEndpoints
    {
        public static RouteGroupBuilder MapClinicalCaseEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", ClinicalCaseHandlers.GetById)
                .WithName("GetClinicalCase")
                .Produces<ClinicalCaseResponse>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status404NotFound);

            group.MapGet("/clinical_cases", ClinicalCaseHandlers.List)
                .WithName("ListClinicalCases")
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces<IEnumerable<ClinicalCaseResponse>>(StatusCodes.Status200OK);

            group.MapPost("/", ClinicalCaseHandlers.Create)
                .WithName("CreateClinicalCase")
                .Produces<ClinicalCaseResponse>(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status400BadRequest);

            group.MapPut("/{id}", ClinicalCaseHandlers.Update)
                .WithName("UpdateClinicalCase")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status400BadRequest);

            group.MapDelete("/{id}", ClinicalCaseHandlers.Delete)
                .WithName("DeleteClinicalCase")
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces<String>(StatusCodes.Status200OK);

            group.MapPut("/{id}/toggle status", ClinicalCaseHandlers.ToggleStatus)
                .WithName("ToggleClinicalCaseStatus")
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces<String>(StatusCodes.Status200OK);

            return group;
        }
    }
}