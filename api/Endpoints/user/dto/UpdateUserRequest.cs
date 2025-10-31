using System;

namespace api.Endpoints.user.dto;

public class UpdateUserRequest
{
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Gender { get; set; }
    public DateOnly? Birthday { get; set; }
    public string? Address { get; set; }
    public string? AID { get; set; }
    public string? EID { get; set; }
    public string? LID { get; set; }
}
