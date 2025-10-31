using System;
using System.Collections.Generic;

namespace api.Endpoints.resource.dto;

public class ResourceResponse
{
    public string Id { get; set; } = default!;
    public string Tittle { get; set; } = default!;
    public string Content { get; set; } = default!;
    public string Link { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<Author> Authors { get; set; } = new();
}
