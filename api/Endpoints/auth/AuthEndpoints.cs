using api.Endpoints.auth;

namespace api.Endpoints
{
    public static class AuthEndpoints
    {
        public static RouteGroupBuilder MapAuthEndpoints(this RouteGroupBuilder group)
        {
            group.MapPost("/sign_in", AuthHandlers.SignIn);
            group.MapPost("/sign_up", AuthHandlers.SignUp);
            group.MapPut("/changePassword", AuthHandlers.ChangePassword);
            group.MapPost("/forgotPassword", AuthHandlers.ForgotPassword);

            return group;
        }
    }
}