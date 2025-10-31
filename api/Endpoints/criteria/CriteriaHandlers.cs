using api.Endpoints.criteria.dto;

namespace api.Endpoints.criteria
{
    public static class CriteriaHandlers
    {
        public static IResult GetById(string id)
        {
            var svc = new CriteriaService();
            var res = svc.GetById(id);
            return Results.Ok(res);
        }

        public static IResult List()
        {
            var svc = new CriteriaService();
            var list = svc.List();
            return Results.Ok(list);
        }

        public static IResult Create(CriteriaRequest request)
        {
            var svc = new CriteriaService();
            var created = svc.Create(request);
            return Results.Created($"/criteria/{created.Id}", created);
        }

        public static IResult Update(string id, UpdateCriteriaRequest request)
        {
            var svc = new CriteriaService();
            var ok = svc.Update(id, request);
            return ok.Equals(true) ? Results.Ok(new { message = "Updated" })
                    : Results.Ok(new { message = "Updated Failed" });
        }

        public static IResult Delete(string id)
        {
            var svc = new CriteriaService();
            var ok = svc.Delete(id);
            return ok.Equals(true) ? Results.Ok(new { message = "Deleted" })
                    : Results.Ok(new { message = "Deleted Failed" });
        }
    }
}
