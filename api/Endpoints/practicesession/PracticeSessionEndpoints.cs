using api.Endpoints.practicesession;
using api.Endpoints.practicesession.dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace api.Endpoints.practicesession
{
    public static class PracticeSessionEndpoints
    {
        public static RouteGroupBuilder MapPracticeSessionEndpoints(this RouteGroupBuilder group)
        {
            group.MapPost("/start-practice", PracticeSessionHandlers.StartPracticeSession)
                .WithName("StartPracticeSession")
                //.WithSummary("Create a new Practice Session and load related facilities (e.g., VirtualPatient, AI Assistant, etc.)")
                .Produces<PracticeSessionResponse>(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapPost("/evaluate", PracticeSessionHandlers.EvaluatePracticeSession)
                .WithName("EvaluatePracticeSession")
                //.WithSummary("Submit the final result of a learner and receive evaluation from the system")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapPost("/ai-assistant", PracticeSessionHandlers.AskAIAssistant)
                .WithName("AskAIAssistant")
                //.WithSummary("Ask AI Assistant to get a guideline for the current practice")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapPost("/virtualpatient", PracticeSessionHandlers.AskVirtualPatient)
                .WithName("AskVirtualPatient")
                //.WithSummary("Ask Virtual Patient for additional information about the case")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapGet("/{id}", PracticeSessionHandlers.GetPracticeSessionById)
                .WithName("GetPracticeSessionById")
                //.WithSummary("Get a practice session by ID")
                .Produces<PracticeSessionResponse>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapPost("/", PracticeSessionHandlers.CreatePracticeSession)
                .WithName("CreatePracticeSession")
                //.WithSummary("Create a new practice session")
                .Produces<PracticeSessionResponse>(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapPut("/{id}", PracticeSessionHandlers.UpdatePracticeSession)
                .WithName("UpdatePracticeSession")
                //.WithSummary("Update a practice session by ID")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapDelete("/{id}", PracticeSessionHandlers.DeletePracticeSession)
                .WithName("DeletePracticeSession")
                //.WithSummary("Delete a practice session by ID")
                .Produces<String>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapGet("/practisesessions", PracticeSessionHandlers.GetAllPracticeSessions)
                .WithName("GetAllPracticeSessions")
                //.WithSummary("Retrieve all practice sessions")
                .Produces<IEnumerable<PracticeSessionResponse>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status500InternalServerError);

            return group;
        }
    }
}