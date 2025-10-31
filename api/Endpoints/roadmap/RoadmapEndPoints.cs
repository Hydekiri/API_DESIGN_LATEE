using api.Endpoints.roadmap;
using api.Endpoints.roadmap.dto;

namespace api.Endpoints.roadmap
{
    public static class RoadmapEndpoints
    {
        public static RouteGroupBuilder MapRoadmapEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", RoadmapHandlers.GetById)
                 .WithName("GetRoadmapById")
                 .Produces<RoadmapResponse>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status404NotFound)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapPost("/", RoadmapHandlers.Create)
                 .WithName("CreateRoadmap")
                 .Produces<RoadmapResponse>(StatusCodes.Status201Created)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapPut("/{id}", RoadmapHandlers.Update)
                 .WithName("UpdateRoadmap")
                 .Produces<string>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status404NotFound)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("/roadmaps", RoadmapHandlers.List)
                 .WithName("GetAllRoadmaps")
                 .Produces<IEnumerable<RoadmapResponse>>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status404NotFound)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("/roadmaps/user/{id}", RoadmapHandlers.GetByUser)
                 .WithName("GetRoadmapByUser")
                 .Produces<IEnumerable<RoadmapResponse>>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status401Unauthorized)
                 .Produces(StatusCodes.Status404NotFound);

            return group;
        }
    }
}