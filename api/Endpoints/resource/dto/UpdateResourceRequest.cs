namespace api.Endpoints.resource.dto;

public class UpdateResourceRequest
{
    public string? Tittle { get; set; }
    public string? Content { get; set; }
    public string? Link { get; set; }
    public List<Author>? Authors { get; set; }
}
