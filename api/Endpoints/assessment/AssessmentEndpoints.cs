using api.Endpoints.assessment;
using api.Endpoints.assessment.dto;

namespace api.Endpoints.assessment
{
    public static class AssessmentEndpoints
    {
        public static RouteGroupBuilder MapAssessmentEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/{id}", AssessmentHandlers.GetById)
                .WithName("GetAssessment")
                .Produces<AssessmentResponse>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("/assessments", AssessmentHandlers.List)
                .WithName("ListAssessments")
                .Produces<IEnumerable<AssessmentResponse>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapPost("/", AssessmentHandlers.Create)
                .WithName("CreateAssessment")
                .Produces<AssessmentResponse>(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapPut("/{id}", AssessmentHandlers.Update)
                .WithName("UpdateAssessment")
                .Produces<string>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status401Unauthorized);

            group.MapDelete("/{id}", AssessmentHandlers.Delete)
                .WithName("DeleteAssessment")
                .Produces<string>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized);

            return group;
        }
    }
}