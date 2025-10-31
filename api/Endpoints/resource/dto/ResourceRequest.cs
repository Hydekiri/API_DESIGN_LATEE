using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace api.Endpoints.resource.dto;

public class ResourceRequest
{
    [Required] public string Tittle { get; set; } = default!;
    public string Content { get; set; } = default!;
    public string Link { get; set; } = default!;
    public List<Author> Authors { get; set; } = new();
}