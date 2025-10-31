using api.Endpoints.feedback.dto;

namespace api.Endpoints.feedback
{
    public static class FeedbackEndpoints
    {
        public static RouteGroupBuilder MapFeedbackEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", FeedBackHandlers.GetById)
                .WithName("GetFeedbackById")
                //.WithSummary("Get feedback by ID")
                .Produces<FeedBackResponse>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);
            
            group.MapPost("/", FeedBackHandlers.Create)
                .WithName("CreateFeedback")
                //.WithSummary("Submit new feedback")
                .Produces<FeedBackResponse>(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);
            
            group.MapPut("/{id}", FeedBackHandlers.Reply)
                .WithName("ReplyFeedback")
                //.WithSummary("Admin replies to feedback and sets description")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);
            
            group.MapGet("/feedbacks", FeedBackHandlers.GetAll)
                .WithName("GetAllFeedbacks")
                //.WithSummary("List all feedbacks")
                .Produces<IEnumerable<FeedBackResponse>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);
            
            group.MapGet("/feedbacks/user/{id}", FeedBackHandlers.GetByUser)
                .WithName("GetFeedbacksByUser")
                //.WithSummary("Get all feedbacks of a specific user")
                .Produces<IEnumerable<FeedBackResponse>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);

            return group;
        }
    }
}