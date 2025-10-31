using api.Endpoints.question.dto;

namespace api.Endpoints.question
{
    public static class QuestionHandlers
    {
        public static IResult GetById(string id)
        {
            var svc = new QuestionService();
            var res = svc.GetById(id);
            return Results.Ok(res);
        }

        public static IResult List()
        {
            var svc = new QuestionService();
            var list = svc.List();
            return Results.Ok(list);
        }

        public static IResult Create(QuestionRequest request)
        {
            var svc = new QuestionService();
            var created = svc.Create(request);
            return Results.Created($"/question/{created.Id}", created);
        }

        public static IResult Update(string id, UpdateQuestionRequest request)
        {
            var svc = new QuestionService();
            var ok = svc.Update(id, request);
            return ok.Equals(true) ? Results.Ok(new { message = "Updated" })
                    : Results.Ok(new { message = "Updated Failed" });
        }

        public static IResult Delete(string id)
        {
            var svc = new QuestionService();
            var ok = svc.Delete(id);
            return ok.Equals(true) ? Results.Ok(new { message = "Deleted" })
                    : Results.Ok(new { message = "Deleted Failed" });
        }
    }
}
