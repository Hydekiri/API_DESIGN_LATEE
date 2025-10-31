using api.Endpoints.question.dto;
using System.Collections.Generic;

namespace api.Endpoints.question
{
    public interface IQuestionService
    {
        QuestionResponse GetById(string id);
        IEnumerable<QuestionResponse> List();
        QuestionResponse Create(QuestionRequest request);
        bool Update(string id, UpdateQuestionRequest request);
        bool Delete(string id);
    }

    public class QuestionService : IQuestionService
    {
        public QuestionResponse GetById(string id)
        {
            return new QuestionResponse
            {
                Id = id,
                Question = $"Sample question {id}",
                Answer = "Answer",
                CreatedAt = System.DateTime.UtcNow.AddDays(-1),
                QuestionOptions = new List<string> { "A", "B", "C", "D" }
            };
        }

        public IEnumerable<QuestionResponse> List()
        {
            return new[] {
                new QuestionResponse { Id = "1", Question = "Q1", Answer = "A", CreatedAt = System.DateTime.UtcNow.AddDays(-2), QuestionOptions = new List<string>{"A","B"} },
                new QuestionResponse { Id = "2", Question = "Q2", Answer = "B", CreatedAt = System.DateTime.UtcNow.AddDays(-1), QuestionOptions = new List<string>{"A","B","C"} }
            };
        }

        public QuestionResponse Create(QuestionRequest request)
        {
            return new QuestionResponse
            {
                Id = System.Guid.NewGuid().ToString(),
                Question = request.Question,
                Answer = request.Answer,
                CreatedAt = System.DateTime.UtcNow,
                QuestionOptions = request.QuestionOptions ?? new List<string>()
            };
        }

        public bool Update(string id, UpdateQuestionRequest request)
        {
            // TODO: persist update
            return true;
        }

        public bool Delete(string id)
        {
            // TODO: delete from store
            return true;
        }
    }
}
