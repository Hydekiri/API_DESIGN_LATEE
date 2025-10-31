using api.Endpoints;
using api.Endpoints.assessment;
using api.Endpoints.auth;
using api.Endpoints.clinicalcase;
using api.Endpoints.criteria;
using api.Endpoints.evaluation;
using api.Endpoints.feedback;
using api.Endpoints.guideline;
using api.Endpoints.issue;
using api.Endpoints.notification;
using api.Endpoints.practicesession;
using api.Endpoints.question;
using api.Endpoints.resource;
using api.Endpoints.roadmap;
using api.Endpoints.user;
using api.Endpoints.virtualpatient;

var builder = WebApplication.CreateBuilder(args);

// Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => { c.SwaggerDoc("v1", new() { Title = "Clinical Training API", Version = "v1" }); });

var app = builder.Build();

// Luôn bật Swagger UI (nếu muốn chỉ bật khi dev thì thêm check env)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.RoutePrefix = "swagger"; // UI ở đường dẫn /swagger
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Clinical Training API v1");
});

app.UseHttpsRedirection();

// ====== AUTHENTICATION ======
app.MapGroup("/auth")
    .WithTags("Authentication")
    .MapAuthEndpoints();

// ====== USER MANAGEMENT ======
app.MapGroup("/user")
    .WithTags("User Management")
    .MapUserEndpoints();

// ====== CLINICAL CASE ======
app.MapGroup("/clinicalcase")
    .WithTags("Clinical Case")
    .MapClinicalCaseEndpoints();

// ====== VIRTUAL PATIENT ======
app.MapGroup("/virtualpatient")
    .WithTags("Virtual Patient")
    .MapVirtualPatientEndpoints();

// ====== GUIDELINE ======
app.MapGroup("/guideline")
    .WithTags("Guideline")
    .MapGuidelineEndpoints();

// ====== CRITERIA ======
app.MapGroup("/criteria")
    .WithTags("Criteria")
    .MapCriteriaEndpoints();

// ====== NOTIFICATION ======
app.MapGroup("/notification")
    .WithTags("Notification")
    .MapNotificationEndpoints();

// ====== PRACTICE SESSION ======
app.MapGroup("/practicesession")
    .WithTags("Practice Session")
    .MapPracticeSessionEndpoints();

// ====== RESOURCE ======
app.MapGroup("/resource")
    .WithTags("Resource")
    .MapResourceEndpoints();

// ====== ASSESSMENT ======
app.MapGroup("/assessment")
    .WithTags("Assessment")
    .MapAssessmentEndpoints();

app.MapGroup("/feedback")
    .WithTags("Feedback")
    .MapFeedbackEndpoints();

app.MapGroup("/evaluation")
    .WithTags("Evaluation")
    .MapEvaluationEndpoints();

app.MapGroup("/issue")
    .WithTags("Issue")
    .MapIssueEndpoints();

app.MapGroup("/roadmap")
    .WithTags("Roadmap")
    .MapRoadmapEndpoints();

app.MapGroup("/question")
    .WithTags("Question")
    .MapQuestionEndpoints();

app.Run();