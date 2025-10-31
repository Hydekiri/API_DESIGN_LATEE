using api.Endpoints.feedback.dto;

namespace api.Endpoints.feedback;

public interface IFeedBackService
{
    FeedBackResponse GetById(string id);
    IEnumerable<FeedBackResponse> GetAll();
    IEnumerable<FeedBackResponse> GetByUser(string userId);
    FeedBackResponse Create(FeedBackRequest request);
    bool Reply(string id, UpdateFeedBackRequest request);
}

public class FeedBackService : IFeedBackService
{
    // Note: This is a simple in-memory/stub implementation to satisfy the handlers.
    // Replace with repository/DB logic and DI in a real app.

    public FeedBackResponse GetById(string id)
    {
        return new FeedBackResponse
        {
            Id = id,
            CreatedAt = DateTime.UtcNow,
            Description = "Sample feedback description",
            LearnerId = "learner-123",
            Reply = "Sample reply"
        };
    }

    public IEnumerable<FeedBackResponse> GetAll()
    {
        return new List<FeedBackResponse>
        {
            new FeedBackResponse
            {
                Id = "1",
                CreatedAt = DateTime.UtcNow,
                Description = "Feedback 1",
                LearnerId = "learner-1",
                Reply = "Sample reply"
            },
            new FeedBackResponse
            {
                Id = "2",
                CreatedAt = DateTime.UtcNow,
                Description = "Feedback 2",
                LearnerId = "learner-2",
                Reply = "Sample reply"
            }
        };
    }

    public IEnumerable<FeedBackResponse> GetByUser(string userId)
    {
        // Return a filtered sample list
        return GetAll().Where(f => f.LearnerId == userId);
    }

    public FeedBackResponse Create(FeedBackRequest request)
    {
        return new FeedBackResponse
        {
            Id = Guid.NewGuid().ToString(),
            CreatedAt = DateTime.UtcNow,
            Description = request.Description,
            LearnerId = request.LearnerId,
            Reply = "Sample reply"
        };
    }

    public bool Reply(string id, UpdateFeedBackRequest request)
    {
        // In a real implementation, persist the reply and return success/failure
        return true;
    }
}
