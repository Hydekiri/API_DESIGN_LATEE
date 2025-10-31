using api.Endpoints.criteria.dto;
using System.Collections.Generic;

namespace api.Endpoints.criteria
{
    public interface ICriteriaService
    {
        CriteriaResponse GetById(string id);
        IEnumerable<CriteriaResponse> List();
        CriteriaResponse Create(CriteriaRequest request);
        bool Update(string id, UpdateCriteriaRequest request);
        bool Delete(string id);
    }

    public class CriteriaService : ICriteriaService
    {
        public CriteriaResponse GetById(string id)
        {
            return new CriteriaResponse
            {
                Id = id,
                Description = $"Criteria {id} description",
                CreatedAt = System.DateTime.UtcNow.AddDays(-1),
                UpdatedAt = System.DateTime.UtcNow,
                Version = 1
            };
        }

        public IEnumerable<CriteriaResponse> List()
        {
            return new[] {
                new CriteriaResponse { Id = "1", Description = "Criteria 1", CreatedAt = System.DateTime.UtcNow.AddDays(-2), UpdatedAt = System.DateTime.UtcNow.AddDays(-1), Version = 1 },
                new CriteriaResponse { Id = "2", Description = "Criteria 2", CreatedAt = System.DateTime.UtcNow.AddDays(-3), UpdatedAt = System.DateTime.UtcNow.AddDays(-2), Version = 2 }
            };
        }

        public CriteriaResponse Create(CriteriaRequest request)
        {
            return new CriteriaResponse
            {
                Id = System.Guid.NewGuid().ToString(),
                Description = request.Description,
                CreatedAt = System.DateTime.UtcNow,
                UpdatedAt = System.DateTime.UtcNow,
                Version = 1
            };
        }

        public bool Update(string id, UpdateCriteriaRequest request)
        {
            // TODO: perform update with concurrency/version check
            return true;
        }

        public bool Delete(string id)
        {
            // TODO: perform delete
            return true;
        }
    }
}
