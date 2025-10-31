namespace api.Endpoints.auth.dto;

public class AuthResponse{
    public string UserId { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Token { get; set; } = default!;
}