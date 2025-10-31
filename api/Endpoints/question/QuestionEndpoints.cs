using api.Endpoints.question;
using api.Endpoints.question.dto;

namespace api.Endpoints.question
{
    public static class QuestionEndpoints
    {
        public static RouteGroupBuilder MapQuestionEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", QuestionHandlers.GetById)
                 .WithName("GetQuestionById")
                 .Produces<QuestionResponse>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status404NotFound);

            group.MapGet("/questions", QuestionHandlers.List)
                 .WithName("ListQuestions")
                 .Produces<IEnumerable<QuestionResponse>>(StatusCodes.Status200OK);

            group.MapPost("/", QuestionHandlers.Create)
                 .WithName("CreateQuestion")
                 .Produces<QuestionResponse>(StatusCodes.Status201Created)
                 .Produces(StatusCodes.Status400BadRequest);

            group.MapPut("/{id}", QuestionHandlers.Update)
                 .WithName("UpdateQuestion")
                 .Produces<string>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status400BadRequest)
                 .Produces(StatusCodes.Status404NotFound);

            group.MapDelete("/{id}", QuestionHandlers.Delete)
                 .WithName("DeleteQuestion")
                 .Produces<string>(StatusCodes.Status200OK)
                 .Produces(StatusCodes.Status400BadRequest);

            return group;
        }
    }
}
