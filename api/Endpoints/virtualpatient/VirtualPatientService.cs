using api.Endpoints.virtualpatient.dto;
using System.Collections.Generic;

namespace api.Endpoints.virtualpatient
{
    public interface IVirtualPatientService
    {
        VirtualPatientResponse GetById(string id);
        IEnumerable<VirtualPatientResponse> List();
        VirtualPatientResponse Create(VirtualPatientRequest request);
        bool Update(string id, UpdateVirtualPatientRequest request);
        bool Delete(string id);
        bool ToggleStatus(string id);
    }

    public class VirtualPatientService : IVirtualPatientService
    {
        public VirtualPatientResponse GetById(string id)
        {
            return new VirtualPatientResponse
            {
                Id = id,
                VisitReason = "General check",
                Description = "Sample virtual patient",
                Symtom = "Headache",
                Behaviors = "Cooperative",
                MedicalHistory = "None",
                ResponsePattern = "Detailed",
                CreatedAt = System.DateTime.UtcNow.AddDays(-2),
                UpdatedAt = System.DateTime.UtcNow,
                ClinicalCaseId = System.Guid.NewGuid().ToString()
            };
        }

        public IEnumerable<VirtualPatientResponse> List()
        {
            return new[] {
                GetById("1"),
                GetById("2")
            };
        }

        public VirtualPatientResponse Create(VirtualPatientRequest request)
        {
            return new VirtualPatientResponse
            {
                Id = System.Guid.NewGuid().ToString(),
                VisitReason = request.VisitReason,
                Description = request.Description,
                Symtom = request.Symtom,
                Behaviors = request.Behaviors,
                MedicalHistory = request.MedicalHistory,
                ResponsePattern = request.ResponsePattern,
                CreatedAt = System.DateTime.UtcNow,
                UpdatedAt = System.DateTime.UtcNow,
                ClinicalCaseId = request.ClinicalCaseId
            };
        }

        public bool Update(string id, UpdateVirtualPatientRequest request)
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
            // TODO: toggle status
            return true;
        }
    }
}
