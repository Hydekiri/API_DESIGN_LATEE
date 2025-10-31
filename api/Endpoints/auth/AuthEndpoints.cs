using api.Endpoints.auth;
using api.Endpoints.auth.dto;

namespace api.Endpoints.auth;

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/sign_in", AuthHandlers.SignIn)
            .WithName("SignIn")
            .Produces<AuthResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapPost("/sign_up", AuthHandlers.SignUp)
            .WithName("SignUp")
            .Produces<AuthResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapPut("/changePassword", AuthHandlers.ChangePassword)
            .WithName("ChangePassword")
            .Produces<String>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapPost("/forgotPassword", AuthHandlers.ForgotPassword)
            .WithName("ForgotPassword")
            .Produces<String>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);

        return group;
    }
}