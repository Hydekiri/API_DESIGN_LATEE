using api.Endpoints.evaluation.dto;
using System.Collections.Generic;

namespace api.Endpoints.evaluation
{
    public interface IEvaluationService
    {
        EvaluationResponse GetById(string id);
        IEnumerable<EvaluationResponse> GetAll();
        IEnumerable<EvaluationResponse> GetByUser(string userId);
        IEnumerable<EvaluationResponse> GetByPracticeSession(string practiceSessionId);
        EvaluationResponse Create(EvaluationRequest request);
        bool Update(string id, UpdateEvaluationRequest request);
    }

    public class EvaluationService : IEvaluationService
    {
        public EvaluationResponse GetById(string id)
        {
            return new EvaluationResponse
            {
                Id = id,
                Score = 85,
                Exp = 150,
                Duration = 45,
                FeedBack = "Good job",
                CreatedAt = System.DateTime.UtcNow.AddHours(-2),
                PracticeId = System.Guid.NewGuid().ToString()
            };
        }

        public IEnumerable<EvaluationResponse> GetAll()
        {
            return new[] { GetById("1"), GetById("2") };
        }

        public IEnumerable<EvaluationResponse> GetByUser(string userId)
        {
            // TODO: filter by userId
            return GetAll();
        }

        public IEnumerable<EvaluationResponse> GetByPracticeSession(string practiceSessionId)
        {
            // TODO: filter by practice session id
            return GetAll();
        }

        public EvaluationResponse Create(EvaluationRequest request)
        {
            return new EvaluationResponse
            {
                Id = System.Guid.NewGuid().ToString(),
                Score = request.Score,
                Exp = request.Exp,
                Duration = request.Duration,
                FeedBack = request.FeedBack,
                CreatedAt = System.DateTime.UtcNow,
                PracticeId = request.PracticeId
            };
        }

        public bool Update(string id, UpdateEvaluationRequest request)
        {
            // TODO: perform update
            return true;
        }
    }
}
