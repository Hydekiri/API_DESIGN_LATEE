using System.ComponentModel.DataAnnotations;
using api.Endpoints.dto;

namespace api.Endpoints.auth.dto;

public class SignInRequest
{
    [Required] public string Email { get; set; } = default!;
    [Required] public string Password { get; set; } = default!;
}

public class SignUpRequest
{
    [Required] public string Email { get; set; } = default!;
    [Required, EmailAddress] public string Password { get; set; } = default!;
    [Required] public string FullName { get; set; } = default!;
    [Required] public string SSN { get; set; } = default!;
    [Required] public string Gender { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Address { get; set; } = default!;
    public DateOnly BirthDay { get; set; } = default!;
    [Required] public Role Role { get; set; } = default!;
}

public class ChangePasswordRequest
{
    [Required] public string OldPassword { get; set; } = default!;
    [Required] public string NewPassword { get; set; } = default!;
}

public class ForgotPasswordRequest
{
    [Required] public string Email { get; set; } = default!;
}