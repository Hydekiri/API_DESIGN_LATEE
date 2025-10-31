using api.Endpoints.issue.dto;

namespace api.Endpoints.issue
{
    public static class IssueEndpoints
    {
        public static RouteGroupBuilder MapIssueEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", IssueHandlers.GetById)
                .WithName("GetIssueById")
                //.WithSummary("Get issue by ID with its resolution if available")
                .Produces<IssueResponse>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapPost("/", IssueHandlers.Create)
                .WithName("CreateIssue")
                //.WithSummary("Create a new issue (from assessment or practice session)")
                .Produces<IssueResponse>(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapPost("/resolve/{id}", IssueHandlers.Resolve)
                .WithName("ResolveIssue")
                //.WithSummary("Expert resolves an issue")
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound).Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("/issues", IssueHandlers.GetAll)
                .WithName("GetAllIssues")
                //.WithSummary("List all issues")
                .Produces<IEnumerable<IssueResponse>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("/issues/user/{id}", IssueHandlers.GetByUser)
                .WithName("GetIssuesByUser")
                //.WithSummary("List all issues reported by a user")
                .Produces<IEnumerable<IssueResponse>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("/issues/assessment/{id}", IssueHandlers.GetByAssessment)
                .WithName("GetIssuesByAssessment")
                //.WithSummary("List all issues for a specific assessment")
                .Produces<IEnumerable<IssueResponse>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("/issues/practicesession/{id}", IssueHandlers.GetByPracticeSession)
                .WithName("GetIssuesByPracticeSession")
                //.WithSummary("List all issues for a specific practice session")
                .Produces<IEnumerable<IssueResponse>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);

            return group;
        }
    }
}