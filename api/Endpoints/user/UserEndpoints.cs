using api.Endpoints.user;
using api.Endpoints.user.dto;

namespace api.Endpoints.user
{
    public static class UserEndpoints
    {
        public static RouteGroupBuilder MapUserEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", UserHandlers.GetById)
                 .WithName("GetUser")
                 .Produces<UserResponse>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status404NotFound)
                 .Produces(StatusCodes.Status401Unauthorized)
                 .Produces(StatusCodes.Status400BadRequest);

            group.MapGet("/users", UserHandlers.List)
                 .WithName("ListUsers")
                 .Produces<IEnumerable<UserResponse>>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status401Unauthorized)
                 .Produces(StatusCodes.Status400BadRequest);

            group.MapPost("/", UserHandlers.Create)
                 .WithName("CreateUser")
                 .Produces<UserResponse>(StatusCodes.Status201Created)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapPut("/{id}", UserHandlers.Update)
                 .WithName("UpdateUser")
                 .Produces<String>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status401Unauthorized)
                 .Produces(StatusCodes.Status404NotFound);

            group.MapDelete("/{id}", UserHandlers.Delete)
                 .WithName("DeleteUser")
                 .Produces<String>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status401Unauthorized);

            group.MapPut("/{id}/toggle_status", UserHandlers.ToggleStatus)
                 .WithName("ToggleUserStatus")
                 .Produces<String>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status401Unauthorized)
                 .Produces(StatusCodes.Status400BadRequest);

            return group;
        }
    }
}