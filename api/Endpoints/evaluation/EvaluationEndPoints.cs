using api.Endpoints.evaluation;
using api.Endpoints.evaluation.dto;

namespace api.Endpoints.evaluation
{
    public static class EvaluationEndpoints
    {
        public static RouteGroupBuilder MapEvaluationEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", EvaluationHandlers.GetById)
                .WithName("GetEvaluationById")
                //.WithSummary("Get evaluation by ID")
                .Produces<EvaluationResponse>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);
            
            group.MapPost("/", EvaluationHandlers.Create)
                .WithName("CreateEvaluation")
                //.WithSummary("Create a new evaluation")
                .Produces<EvaluationResponse>(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);
            
            group.MapPut("/{id}", EvaluationHandlers.Update)
                .WithName("UpdateEvaluation")
                //.WithSummary("Update evaluation data")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);
            
            group.MapGet("/evaluations", EvaluationHandlers.GetAll)
                .WithName("GetAllEvaluations")
                //.WithSummary("List all evaluations")
                .Produces<IEnumerable<EvaluationResponse>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);
            
            group.MapGet("/evaluations/user/{id}", EvaluationHandlers.GetByUser)
                .WithName("GetEvaluationsByUser")
                //.WithSummary("List all evaluations of a user")
                .Produces<IEnumerable<EvaluationResponse>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);
            
            group.MapGet("/evaluations/practicesession/{id}", EvaluationHandlers.GetByPracticeSession)
                .WithName("GetEvaluationsByPracticeSession")
                //.WithSummary("List evaluations for a practice session")
                .Produces<IEnumerable<EvaluationResponse>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);

            return group;
        }
    }
}
