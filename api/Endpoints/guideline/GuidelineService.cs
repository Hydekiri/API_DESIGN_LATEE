using api.Endpoints.guideline.dto;
using System.Collections.Generic;

namespace api.Endpoints.guideline
{
    public interface IGuidelineService
    {
        GuidelineResponse GetById(string id);
        IEnumerable<GuidelineResponse> List();
        GuidelineResponse Create(GuidelineRequest request);
        bool Update(string id, UpdateGuidelineRequest request);
        bool Delete(string id);
    }

    public class GuidelineService : IGuidelineService
    {
        public GuidelineResponse GetById(string id)
        {
            return new GuidelineResponse
            {
                Id = id,
                Description = $"Guideline {id} description",
                CreatedAt = System.DateTime.UtcNow.AddDays(-1),
                UpdatedAt = System.DateTime.UtcNow,
                Version = 1
            };
        }

        public IEnumerable<GuidelineResponse> List()
        {
            return new[] {
                new GuidelineResponse { Id = "1", Description = "Guideline 1", CreatedAt = System.DateTime.UtcNow.AddDays(-2), UpdatedAt = System.DateTime.UtcNow.AddDays(-1), Version = 1 },
                new GuidelineResponse { Id = "2", Description = "Guideline 2", CreatedAt = System.DateTime.UtcNow.AddDays(-3), UpdatedAt = System.DateTime.UtcNow.AddDays(-2), Version = 2 }
            };
        }

        public GuidelineResponse Create(GuidelineRequest request)
        {
            return new GuidelineResponse
            {
                Id = System.Guid.NewGuid().ToString(),
                Description = request.Description,
                CreatedAt = System.DateTime.UtcNow,
                UpdatedAt = System.DateTime.UtcNow,
                Version = 1
            };
        }

        public bool Update(string id, UpdateGuidelineRequest request)
        {
            // TODO: implement update logic
            return true;
        }

        public bool Delete(string id)
        {
            // TODO: implement delete logic
            return true;
        }
    }
}
