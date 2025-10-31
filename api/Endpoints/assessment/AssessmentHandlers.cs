using api.Endpoints.assessment.dto;

namespace api.Endpoints.assessment
{
    public static class AssessmentHandlers
    {
        public static IResult GetById(string id)
        {
            var svc = new AssessmentService();
            var res = svc.GetById(id);
            return Results.Ok(res);
        }

        public static IResult List()
        {
            var svc = new AssessmentService();
            var list = svc.List();
            return Results.Ok(list);
        }

        public static IResult Create(AssessmentRequest request)
        {
            var svc = new AssessmentService();
            var created = svc.Create(request);
            return Results.Created($"/assessments/{created.Id}", created);
        }

        public static IResult Update(string id, UpdateAssessmentRequest request)
        {
            var svc = new AssessmentService();
            var ok = svc.Update(id, request);
            return ok.Equals(true) ? Results.Ok(new { message = "Updated" })
                    : Results.Ok(new { message = "Updated Failed" });
        }

        public static IResult Delete(string id)
        {
            var svc = new AssessmentService();
            var ok = svc.Delete(id);
            return ok.Equals(true) ? Results.Ok(new { message = "Deleted" })
                    : Results.Ok(new { message = "Delete Failed" });
        }
    }
}
