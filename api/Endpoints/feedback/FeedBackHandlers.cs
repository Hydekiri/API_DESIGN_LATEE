using api.Endpoints.feedback.dto;

namespace api.Endpoints.feedback;

public static class FeedBackHandlers
{
    public static IResult GetById(string id)
    {
        var svc = new FeedBackService();
        var res = svc.GetById(id);
        return Results.Ok(res);
    }

    public static IResult Create(FeedBackRequest request)
    {
        var svc = new FeedBackService();
        var created = svc.Create(request);
        return Results.Created($"/feedback/{created.Id}", created);
    }

    public static IResult Reply(string id, UpdateFeedBackRequest request)
    {
        var svc = new FeedBackService();
        var ok = svc.Reply(id, request);
        return ok.Equals(true) ? Results.Ok(new { message = "Replied" }) : Results.Ok(new { message = "Reply Failed" });
    }

    public static IResult GetAll()
    {
        var svc = new FeedBackService();
        var list = svc.GetAll();
        return Results.Ok(list);
    }

    public static IResult GetByUser(string id)
    {
        var svc = new FeedBackService();
        var list = svc.GetByUser(id);
        return Results.Ok(list);
    }
}
