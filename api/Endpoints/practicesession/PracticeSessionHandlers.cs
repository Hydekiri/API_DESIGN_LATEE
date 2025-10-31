using api.Endpoints.practicesession.dto;

namespace api.Endpoints.practicesession
{
    public static class PracticeSessionHandlers
    {
        public static IResult StartPracticeSession(StartPracticeRequest request)
        {
            var svc = new PracticeSessionService();
            var created = svc.StartPracticeSession(request);
            return Results.Created($"/practisesession/{created.Id}", created);
        }

        public static IResult EvaluatePracticeSession(EvaluatePracticeRequest request)
        {
            var svc = new PracticeSessionService();
            var res = svc.EvaluatePracticeSession(request);
            return Results.Ok(res);
        }

        public static IResult AskAIAssistant(AIAssistantRequest request)
        {
            var svc = new PracticeSessionService();
            var res = svc.AskAIAssistant(request);
            return Results.Ok(res);
        }

        public static IResult AskVirtualPatient(AskVirtualPatientRequest request)
        {
            var svc = new PracticeSessionService();
            var res = svc.AskVirtualPatient(request);
            return Results.Ok(res);
        }

        public static IResult GetPracticeSessionById(string id)
        {
            var svc = new PracticeSessionService();
            var res = svc.GetPracticeSessionById(id);
            return Results.Ok(res);
        }

        public static IResult CreatePracticeSession(PracticeSessionRequest request)
        {
            var svc = new PracticeSessionService();
            var created = svc.CreatePracticeSession(request);
            return Results.Created($"/practisesession/{created.Id}", created);
        }

        public static IResult UpdatePracticeSession(string id, UpdatePracticeSessionRequest request)
        {
            var svc = new PracticeSessionService();
            var ok = svc.UpdatePracticeSession(id, request);
            return ok.Equals(true) ? Results.Ok(new { message = "Updated" }) : Results.Ok(new { message = "Updated Failed" });
        }

        public static IResult DeletePracticeSession(string id)
        {
            var svc = new PracticeSessionService();
            var ok = svc.DeletePracticeSession(id);
            return ok.Equals(true) ? Results.Ok(new { message = "Deleted" }) : Results.Ok(new { message = "Deleted Failed" });
        }

        public static IResult GetAllPracticeSessions()
        {
            var svc = new PracticeSessionService();
            var list = svc.GetAllPracticeSessions();
            return Results.Ok(list);
        }
    }
}
