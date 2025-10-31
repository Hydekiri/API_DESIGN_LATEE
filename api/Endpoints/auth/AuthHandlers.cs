using api.Endpoints.auth.dto;

namespace api.Endpoints.auth
{
    public static class AuthHandlers
    {
        public static IResult SignIn(SignInRequest request)
        {
            // 🔹 Giả sử nhận email, password từ body JSON
            // var request = await context.Request.ReadFromJsonAsync<LoginRequest>();

            // Gọi service thực sự (nếu có)
            // var token = await _authService.SignInAsync(request.Email, request.Password);

            return Results.Ok(new AuthResponse
            {
                UserId = "user-123",
                Name = "John Doe",
                Token = "jwt-token"
            });
        }

        public static IResult SignUp(SignUpRequest request)
        {
            return Results.Ok(new AuthResponse
            {
                UserId = "user-123",
                Name = "John Doe",
                Token = "jwt-token"
            });
        }

        public static IResult ChangePassword(ChangePasswordRequest request)
        {
            return Results.Ok(new { message = "Password Changed" });
        }

        public static IResult ForgotPassword(ForgotPasswordRequest request)
        {
            return Results.Ok(new { message = "Reset Link Sent" });
        }
    }
}