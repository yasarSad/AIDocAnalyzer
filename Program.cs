using AIDocAnalyzer.Models;
using AIDocAnalyzer.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient<AIService>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowAll");
app.UseAuthorization();

// API Endpoints
app.MapPost("/api/analyze", async (DocumentRequest request, AIService aiService) =>
{
    if (string.IsNullOrWhiteSpace(request.Text))
    {
        return Results.BadRequest("Text is required");
    }

    var result = await aiService.AnalyzeDocument(request.Text, request.Task);

    var response = new DocumentResponse
    {
        OriginalText = request.Text.Length > 100 ? request.Text.Substring(0, 100) + "..." : request.Text,
        Result = result,
        Task = request.Task,
        Model = "Hugging Face",
        ProcessedAt = DateTime.UtcNow
    };

    return Results.Ok(response);
});

app.MapGet("/", () => Results.Ok(new { 
    message = "AI Document Analyzer API",
    endpoints = new[] {
        "POST /api/analyze - Analyze documents with AI",
        "GET /swagger - API Documentation"
    }
}));

app.Run();