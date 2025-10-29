namespace api.Endpoints.auth
{
    public static class AuthHandlers
    {

        public static IResult SignIn(HttpContext context)
        {
            // 🔹 Giả sử nhận email, password từ body JSON
            // var request = await context.Request.ReadFromJsonAsync<LoginRequest>();

            // Gọi service thực sự (nếu có)
            // var token = await _authService.SignInAsync(request.Email, request.Password);

            return Results.Ok(new { message = "Sign In Success" });
        }

        public static IResult SignUp(HttpContext context)
        {
            return Results.Ok(new { message = "Sign Up Success" });
        }

        public static IResult ChangePassword(HttpContext context)
        {
            return Results.Ok(new { message = "Password Changed" });
        }

        public static IResult ForgotPassword(HttpContext context)
        {
            return Results.Ok(new { message = "Reset Link Sent" });
        }
    }
}