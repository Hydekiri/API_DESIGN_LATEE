using api.Endpoints.issue.dto;

namespace api.Endpoints.issue;

public interface IIssueService
{
    IssueResponse GetById(string id);
    IEnumerable<IssueResponse> GetAll();
    IEnumerable<IssueResponse> GetByUser(string userId);
    IEnumerable<IssueResponse> GetByAssessment(string assessmentId);
    IEnumerable<IssueResponse> GetByPracticeSession(string practiceId);
    IssueResponse Create(IssueRequest request);
    bool Resolve(string id, ResolveIssueRequest request);
}

public class IssueService : IIssueService
{
    public IssueResponse GetById(string id)
    {
        return new IssueResponse
        {
            Id = id,
            CreatedAt = DateTime.UtcNow,
            Description = "Sample issue description",
            Label = "bug",
            LearnerId = "learner-123",
            Resolved = false
        };
    }

    public IEnumerable<IssueResponse> GetAll()
    {
        return new List<IssueResponse>
        {
            new IssueResponse
            {
                Id = "1",
                CreatedAt = DateTime.UtcNow,
                Description = "Issue 1",
                Label = "question",
                LearnerId = "learner-1",
                Resolved = false
            },
            new IssueResponse
            {
                Id = "2",
                CreatedAt = DateTime.UtcNow,
                Description = "Issue 2",
                Label = "bug",
                LearnerId = "learner-2",
                Resolved = true,
                ResolvedBy = "expert-1",
                ResolutionFeedback = "Fixed in v1"
            }
        };
    }

    public IEnumerable<IssueResponse> GetByUser(string userId)
    {
        return GetAll().Where(i => i.LearnerId == userId);
    }

    public IEnumerable<IssueResponse> GetByAssessment(string assessmentId)
    {
        // Stub: return all items that match the AssessmentId if set
        return GetAll().Where(i => i.AssessmentId == assessmentId);
    }

    public IEnumerable<IssueResponse> GetByPracticeSession(string practiceId)
    {
        return GetAll().Where(i => i.PracticeId == practiceId);
    }

    public IssueResponse Create(IssueRequest request)
    {
        return new IssueResponse
        {
            Id = Guid.NewGuid().ToString(),
            CreatedAt = DateTime.UtcNow,
            Description = request.Description,
            Label = request.Label,
            AssessmentId = request.AssessmentId,
            PracticeId = request.PracticeId,
            LearnerId = request.LearnerId,
            Resolved = false
        };
    }

    public bool Resolve(string id, ResolveIssueRequest request)
    {
        // In a real implementation, persist resolution. Here we return true to indicate success.
        return true;
    }
}