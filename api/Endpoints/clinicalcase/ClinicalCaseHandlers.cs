using api.Endpoints.clinicalcase.dto;

namespace api.Endpoints.clinicalcase
{
    public static class ClinicalCaseHandlers
    {
        public static IResult GetById(string id)
        {
            var svc = new ClinicalCaseService();
            var res = svc.GetById(id);
            return Results.Ok(res);
        }

        public static IResult List()
        {
            var svc = new ClinicalCaseService();
            var list = svc.List();
            return Results.Ok(list);
        }

        public static IResult Create(ClinicalCaseRequest request)
        {
            var svc = new ClinicalCaseService();
            var created = svc.Create(request);
            return Results.Created($"/clinical_case/{created.Id}", created);
        }

        public static IResult Update(string id, UpdateClinicalCaseRequest request)
        {
            var svc = new ClinicalCaseService();
            var updated = svc.Update(id, request);
            return updated.Equals(true)
                ? Results.Ok(new { message = "ClinicalCase Updated" })
                : Results.Ok(new { message = "ClinicalCase Updated Failed" });
        }

        public static IResult Delete(string id)
        {
            var svc = new ClinicalCaseService();
            var deleted = svc.Delete(id);
            return deleted.Equals(true) ? Results.Ok(new { message = "Deleted" })
                    : Results.Ok(new { message = "Deleted Failed" });
        }

        public static IResult ToggleStatus(string id)
        {
            var svc = new ClinicalCaseService();
            var res = svc.ToggleStatus(id);
            return res.Equals(true) ? Results.Ok(new { message = "Status Changed" })
                    : Results.Ok(new { message = "Status Changed Failed" });
        }
    }
}