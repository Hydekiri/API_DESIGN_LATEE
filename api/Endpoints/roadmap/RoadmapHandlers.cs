using api.Endpoints.roadmap.dto;

namespace api.Endpoints.roadmap
{
    public static class RoadmapHandlers
    {
        public static IResult GetById(string id)
        {
            var svc = new RoadmapService();
            var res = svc.GetById(id);
            return Results.Ok(res);
        }

        public static IResult List()
        {
            var svc = new RoadmapService();
            var list = svc.List();
            return Results.Ok(list);
        }

        public static IResult Create(RoadmapRequest request)
        {
            var svc = new RoadmapService();
            var created = svc.Create(request);
            return Results.Created($"/roadmap/{created.Id}", created);
        }

        public static IResult Update(string id, UpdateRoadmapRequest request)
        {
            var svc = new RoadmapService();
            var ok = svc.Update(id, request);
            return ok.Equals(true) ? Results.Ok(new { message = "Updated" })
                    : Results.Ok(new { message = "Updated Failed" });
        }

        public static IResult GetByUser(string id)
        {
            var svc = new RoadmapService();
            var list = svc.ListByUser(id);
            return Results.Ok(list);
        }
    }
}
