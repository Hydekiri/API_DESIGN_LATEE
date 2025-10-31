using api.Endpoints.resource;
using api.Endpoints.resource.dto;

namespace api.Endpoints.resource
{
    public static class ResourceEndpoints
    {
        public static RouteGroupBuilder MapResourceEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", ResourceHandlers.GetById)
                 .WithName("GetResource")
                 .Produces<ResourceResponse>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status404NotFound)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("/resources", ResourceHandlers.List)
                 .WithName("ListResources")
                 .Produces<IEnumerable<ResourceResponse>>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status404NotFound)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapPost("/", ResourceHandlers.Create)
                 .WithName("CreateResource")
                 .Produces<ResourceResponse>(StatusCodes.Status201Created)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapPut("/{id}", ResourceHandlers.Update)
                 .WithName("UpdateResource")
                 .Produces<String>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapDelete("/{id}", ResourceHandlers.Delete)
                 .WithName("DeleteResource")
                 .Produces<String>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapPut("/{id}/toggle_status", ResourceHandlers.ToggleStatus)
                 .WithName("ToggleResourceStatus")
                 .Produces<String>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status401Unauthorized)
                 .Produces(StatusCodes.Status400BadRequest);

            return group;
        }
    }
}