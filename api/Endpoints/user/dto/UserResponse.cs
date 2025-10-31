using System;
using api.Endpoints.dto;

namespace api.Endpoints.user.dto;

public class UserResponse
{
    public string Id { get; set; } = default!;
    public string SSN { get; set; } = default!;
    public Role Role { get; set; }
    public string Email { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Gender { get; set; } = default!;
    public DateOnly Birthday { get; set; }
    public string Address { get; set; } = default!;
    public string? AID { get; set; }
    public string? EID { get; set; }
    public string? LID { get; set; }
}