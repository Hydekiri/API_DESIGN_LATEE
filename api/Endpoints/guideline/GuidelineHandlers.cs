using api.Endpoints.guideline.dto;

namespace api.Endpoints.guideline
{
    public static class GuidelineHandlers
    {
        public static IResult GetById(string id)
        {
            var svc = new GuidelineService();
            var res = svc.GetById(id);
            return Results.Ok(res);
        }

        public static IResult List()
        {
            var svc = new GuidelineService();
            var list = svc.List();
            return Results.Ok(list);
        }

        public static IResult Create(GuidelineRequest request)
        {
            var svc = new GuidelineService();
            var created = svc.Create(request);
            return Results.Created($"/guideline/{created.Id}", created);
        }

        public static IResult Update(string id, UpdateGuidelineRequest request)
        {
            var svc = new GuidelineService();
            var ok = svc.Update(id, request);
            return ok.Equals(true) ? Results.Ok(new { message = "Updated" })
                    : Results.Ok(new { message = "Updated Failed" });
        }

        public static IResult Delete(string id)
        {
            var svc = new GuidelineService();
            var ok = svc.Delete(id);
            return ok.Equals(true) ? Results.Ok(new { message = "Deleted" })
                    : Results.Ok(new { message = "Deleted Failed" });
        }
    }
}
