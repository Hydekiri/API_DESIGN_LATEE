using api.Endpoints.criteria;
using api.Endpoints.criteria.dto;

namespace api.Endpoints
{
    public static class CriteriaEndpoints
    {
        public static RouteGroupBuilder MapCriteriaEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", CriteriaHandlers.GetById)
                 .WithName("GetCriteria")
                 .Produces<CriteriaResponse>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status404NotFound)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("/criteria", CriteriaHandlers.List)
                 .WithName("ListCriteria")
                 .Produces<IEnumerable<CriteriaResponse>>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status404NotFound)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapPost("/", CriteriaHandlers.Create)
                 .WithName("CreateCriteria")
                 .Produces<CriteriaResponse>(StatusCodes.Status201Created)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapPut("/{id}", CriteriaHandlers.Update)
                 .WithName("UpdateCriteria")
                 .Produces<String>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapDelete("/{id}", CriteriaHandlers.Delete)
                 .WithName("DeleteCriteria")
                 .Produces<String>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status401Unauthorized);

            return group;
        }
    }
}