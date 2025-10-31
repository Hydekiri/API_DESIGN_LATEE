using api.Endpoints.issue.dto;

namespace api.Endpoints.issue;

public static class IssueHandlers
{
    public static IResult GetById(string id)
    {
        var svc = new IssueService();
        var res = svc.GetById(id);
        return Results.Ok(res);
    }

    public static IResult Create(IssueRequest request)
    {
        var svc = new IssueService();
        var created = svc.Create(request);
        return Results.Created($"/issue/{created.Id}", created);
    }

    public static IResult Resolve(string id, ResolveIssueRequest request)
    {
        var svc = new IssueService();
        var ok = svc.Resolve(id, request);
        return ok ? Results.Ok(new { message = "Resolved" }) : Results.BadRequest(new { message = "Resolve failed" });
    }

    public static IResult GetAll()
    {
        var svc = new IssueService();
        var list = svc.GetAll();
        return Results.Ok(list);
    }

    public static IResult GetByUser(string id)
    {
        var svc = new IssueService();
        var list = svc.GetByUser(id);
        return Results.Ok(list);
    }

    public static IResult GetByAssessment(string id)
    {
        var svc = new IssueService();
        var list = svc.GetByAssessment(id);
        return Results.Ok(list);
    }

    public static IResult GetByPracticeSession(string id)
    {
        var svc = new IssueService();
        var list = svc.GetByPracticeSession(id);
        return Results.Ok(list);
    }
}