using api.Endpoints.guideline;
using api.Endpoints.guideline.dto;

namespace api.Endpoints.guideline
{
    public static class GuidelineEndpoints
    {
        public static RouteGroupBuilder MapGuidelineEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", GuidelineHandlers.GetById)
                 .WithName("GetGuideline")
                 .Produces<GuidelineResponse>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status404NotFound)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("/guidelines", GuidelineHandlers.List)
                 .WithName("ListGuidelines")
                 .Produces<IEnumerable<GuidelineResponse>>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status404NotFound)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapPost("/", GuidelineHandlers.Create)
                 .WithName("CreateGuideline")
                 .Produces<GuidelineResponse>(StatusCodes.Status201Created)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapPut("/{id}", GuidelineHandlers.Update)
                 .WithName("UpdateGuideline")
                 .Produces<String>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapDelete("/{id}", GuidelineHandlers.Delete)
                 .WithName("DeleteGuideline")
                 .Produces<String>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status401Unauthorized);

            return group;
        }
    }
}