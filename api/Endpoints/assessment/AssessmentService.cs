using api.Endpoints.assessment.dto;
using System.Collections.Generic;

namespace api.Endpoints.assessment
{
    public interface IAssessmentService
    {
        AssessmentResponse GetById(string id);
        IEnumerable<AssessmentResponse> List();
        AssessmentResponse Create(AssessmentRequest request);
        bool Update(string id, UpdateAssessmentRequest request);
        bool Delete(string id);
    }

    public class AssessmentService : IAssessmentService
    {
        public AssessmentResponse GetById(string id)
        {
            return new AssessmentResponse
            {
                Id = id,
                Duration = 60,
                Grade = null,
                StartTime = System.DateTime.UtcNow.AddHours(-1),
                EndTime = System.DateTime.UtcNow.AddHours(1),
                IsActive = true,
                FeedBack = null,
                CreatedAt = System.DateTime.UtcNow.AddDays(-1),
                UpdatedAt = System.DateTime.UtcNow,
                Tittle = $"Assessment {id}",
                MaxAttempt = 3,
                Questions = new List<QuestionDto>
                {
                    new QuestionDto { Id = "q1", Question = "Sample Q1", Answer = "A", CreatedAt = System.DateTime.UtcNow.AddDays(-1), QuestionOptions = new List<string>{ "A","B","C" } }
                }
            };
        }

        public IEnumerable<AssessmentResponse> List()
        {
            return new[] {
                GetById("1"),
                GetById("2")
            };
        }

        public AssessmentResponse Create(AssessmentRequest request)
        {
            return new AssessmentResponse
            {
                Id = System.Guid.NewGuid().ToString(),
                Duration = request.Duration,
                Grade = request.Grade,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                IsActive = request.IsActive,
                FeedBack = request.FeedBack,
                CreatedAt = request.CreatedAt,
                UpdatedAt = request.UpdatedAt,
                Tittle = request.Tittle,
                MaxAttempt = request.MaxAttempt,
                Questions = request.Questions
            };
        }

        public bool Update(string id, UpdateAssessmentRequest request)
        {
            // TODO: persist update with concurrency/version checks
            return true;
        }

        public bool Delete(string id)
        {
            // TODO: perform delete
            return true;
        }
    }
}
