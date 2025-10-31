using api.Endpoints.resource.dto;

namespace api.Endpoints.resource
{
    public static class ResourceHandlers
    {
        public static IResult GetById(string id)
        {
            var svc = new ResourceService();
            var res = svc.GetById(id);
            return Results.Ok(res);
        }

        public static IResult List()
        {
            var svc = new ResourceService();
            var list = svc.List();
            return Results.Ok(list);
        }

        public static IResult Create(ResourceRequest request)
        {
            var svc = new ResourceService();
            var created = svc.Create(request);
            return Results.Created($"/resources/{created.Id}", created);
        }

        public static IResult Update(string id, UpdateResourceRequest request)
        {
            var svc = new ResourceService();
            var ok = svc.Update(id, request);
            return ok.Equals(true) ? Results.Ok(new { message = "Updated" }) : Results.Ok(new { message = "Updated Failed" });
        }

        public static IResult Delete(string id)
        {
            var svc = new ResourceService();
            var ok = svc.Delete(id);
            return ok.Equals(true) ? Results.Ok(new { message = "Deleted" }) : Results.Ok(new { message = "Deleted Failed" });
        }

        public static IResult ToggleStatus(string id)
        {
            var svc = new ResourceService();
            var ok = svc.ToggleStatus(id);
            return ok.Equals(true) ? Results.Ok(new { message = "Toggled" }) : Results.Ok(new { message = "Toggle Failed" });
        }
    }
}
