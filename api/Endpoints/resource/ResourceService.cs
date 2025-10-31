using api.Endpoints.resource.dto;
using System.Collections.Generic;

namespace api.Endpoints.resource
{
    public interface IResourceService
    {
        ResourceResponse GetById(string id);
        IEnumerable<ResourceResponse> List();
        ResourceResponse Create(ResourceRequest request);
        bool Update(string id, UpdateResourceRequest request);
        bool Delete(string id);
        bool ToggleStatus(string id);
    }

    public class ResourceService : IResourceService
    {
        public ResourceResponse GetById(string id)
        {
            return new ResourceResponse
            {
                Id = id,
                Tittle = "Sample title",
                Content = "Sample content",
                Link = "http://example.com",
                CreatedAt = System.DateTime.UtcNow.AddDays(-1),
                UpdatedAt = System.DateTime.UtcNow,
                Authors = new List<Author> { new Author { Name = "Author1" } }
            };
        }

        public IEnumerable<ResourceResponse> List()
        {
            return new[] { GetById("1"), GetById("2") };
        }

        public ResourceResponse Create(ResourceRequest request)
        {
            return new ResourceResponse
            {
                Id = System.Guid.NewGuid().ToString(),
                Tittle = request.Tittle,
                Content = request.Content,
                Link = request.Link,
                CreatedAt = System.DateTime.UtcNow,
                UpdatedAt = System.DateTime.UtcNow,
                Authors = request.Authors
            };
        }

        public bool Update(string id, UpdateResourceRequest request)
        {
            // TODO: implement update
            return true;
        }

        public bool Delete(string id)
        {
            // TODO: implement delete
            return true;
        }

        public bool ToggleStatus(string id)
        {
            // TODO: toggle published/active state
            return true;
        }
    }
}
