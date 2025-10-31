using api.Endpoints.clinicalcase.dto;

namespace api.Endpoints.clinicalcase
{
    public interface IClinicalCaseService
    {
        ClinicalCaseResponse GetById(string id);
        IEnumerable<ClinicalCaseResponse> List();
        ClinicalCaseResponse Create(ClinicalCaseRequest request);
        bool Update(string id, UpdateClinicalCaseRequest request);
        bool Delete(string id);
        bool ToggleStatus(string id);
    }

    public class ClinicalCaseService : IClinicalCaseService
    {
        public ClinicalCaseResponse GetById(string id)
        {
            return new ClinicalCaseResponse
            {
                Id = id,
                Title = $"Clinical Case {id}",
                Description = "Sample clinical case",
                Status = true,
                CreatedBy = "ExpertOne"
            };
        }

        public IEnumerable<ClinicalCaseResponse> List()
        {
            return new[]
            {
                new ClinicalCaseResponse
                    { Id = "1", Title = "Case 1", Description = "Sample", Status = true, CreatedBy = "ExpertOne" },
                new ClinicalCaseResponse
                    { Id = "2", Title = "Case 2", Description = "Sample", Status = false, CreatedBy = "ExpertTwo" }
            };
        }

        public ClinicalCaseResponse Create(ClinicalCaseRequest request)
        {
            return new ClinicalCaseResponse
            {
                Id = "123",
                Title = request.Title,
                Description = request.Description,
                Status = true,
                CreatedBy = "ExpertOne"
            };
        }

        public bool Update(string id, UpdateClinicalCaseRequest request)
        {
            return true;
        }

        public bool Delete(string id)
        {
            return true;
        }

        public bool ToggleStatus(string id)
        {
            return true;
        }
    }
}