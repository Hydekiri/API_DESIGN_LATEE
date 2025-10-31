using api.Endpoints.roadmap.dto;
using System.Collections.Generic;

namespace api.Endpoints.roadmap
{
    public interface IRoadmapService
    {
        RoadmapResponse GetById(string id);
        IEnumerable<RoadmapResponse> List();
        IEnumerable<RoadmapResponse> ListByUser(string learnerId);
        RoadmapResponse Create(RoadmapRequest request);
        bool Update(string id, UpdateRoadmapRequest request);
    }

    public class RoadmapService : IRoadmapService
    {
        public RoadmapResponse GetById(string id)
        {
            return new RoadmapResponse
            {
                Id = id,
                Version = 1,
                Content = $"Roadmap content for {id}",
                CreatedAt = System.DateTime.UtcNow.AddDays(-1),
                LearnerId = "learner-1"
            };
        }

        public IEnumerable<RoadmapResponse> List()
        {
            return new[] {
                new RoadmapResponse { Id = "1", Version = 1, Content = "Roadmap 1", CreatedAt = System.DateTime.UtcNow.AddDays(-5), LearnerId = "learner-1" },
                new RoadmapResponse { Id = "2", Version = 2, Content = "Roadmap 2", CreatedAt = System.DateTime.UtcNow.AddDays(-3), LearnerId = "learner-2" }
            };
        }

        public IEnumerable<RoadmapResponse> ListByUser(string learnerId)
        {
            return new[] {
                new RoadmapResponse { Id = System.Guid.NewGuid().ToString(), Version = 1, Content = $"Roadmap for {learnerId}", CreatedAt = System.DateTime.UtcNow, LearnerId = learnerId }
            };
        }

        public RoadmapResponse Create(RoadmapRequest request)
        {
            return new RoadmapResponse
            {
                Id = System.Guid.NewGuid().ToString(),
                Version = request.Version,
                Content = request.Content,
                CreatedAt = System.DateTime.UtcNow,
                LearnerId = request.LearnerId
            };
        }

        public bool Update(string id, UpdateRoadmapRequest request)
        {
            // TODO: persist update; for now return success
            return true;
        }
    }
}
