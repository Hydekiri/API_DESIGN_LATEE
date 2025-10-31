using System;
using System.ComponentModel.DataAnnotations;
using api.Endpoints.dto;

namespace api.Endpoints.user.dto;

public class UserRequest
{
    [Required] public string SSN { get; set; } = default!;
    [Required] public Role Role { get; set; }
    [Required] public string Email { get; set; } = default!;
    [Required] public string Password { get; set; } = default!;
    [Required] public string Name { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Gender { get; set; } = default!;
    public DateOnly Birthday { get; set; }
    public string Address { get; set; } = default!;
    public string? AID { get; set; }
    public string? EID { get; set; }
    public string? LID { get; set; }
}