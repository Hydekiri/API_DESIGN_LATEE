using api.Endpoints.evaluation.dto;

namespace api.Endpoints.evaluation
{
    public static class EvaluationHandlers
    {
        public static IResult GetById(string id)
        {
            var svc = new EvaluationService();
            var res = svc.GetById(id);
            return Results.Ok(res);
        }

        public static IResult GetAll()
        {
            var svc = new EvaluationService();
            var list = svc.GetAll();
            return Results.Ok(list);
        }

        public static IResult GetByUser(string userId)
        {
            var svc = new EvaluationService();
            var list = svc.GetByUser(userId);
            return Results.Ok(list);
        }

        public static IResult GetByPracticeSession(string practiceSessionId)
        {
            var svc = new EvaluationService();
            var list = svc.GetByPracticeSession(practiceSessionId);
            return Results.Ok(list);
        }

        public static IResult Create(EvaluationRequest request)
        {
            var svc = new EvaluationService();
            var created = svc.Create(request);
            return Results.Created($"/evaluation/{created.Id}", created);
        }

        public static IResult Update(string id, UpdateEvaluationRequest request)
        {
            var svc = new EvaluationService();
            var ok = svc.Update(id, request);
            return ok.Equals(true) ? Results.Ok(new { message = "Updated" }) : Results.Ok(new { message = "Updated Failed" });
        }
    }
}
