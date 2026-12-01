
using Phosite.Backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Hugging Face service
builder.Services.AddHttpClient<GeminiService>();

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware
app.UseCors();
app.UseHttpsRedirection();

// Главная страница API
app.MapGet("/", () => Results.Ok(new
{
    status = "API работает",
    endpoint = "/api/analyze"
}));

// Проверка API
app.MapGet("/api/health", () => Results.Ok(new
{
    status = "healthy",
    application = "Phosite"
}));

// Анализ фотографии
app.MapPost("/api/analyze", async (
    IFormFile photo,
    [Microsoft.AspNetCore.Mvc.FromServices] GeminiService geminiService) =>
{
    // Проверки фотографии остаются здесь

    var result = await geminiService.AnalyzeImageAsync(photo);

    return Results.Ok(new
    {
        message = "Анализ завершён",
        analysis = result
    });
})
.DisableAntiforgery();

// Тест Hugging Face
app.MapGet("/api/ai-test", async (
    [Microsoft.AspNetCore.Mvc.FromServices]HuggingFaceService hfService) =>
{
    var result = await hfService.AskAsync(
        "Ответь одним коротким предложением на русском: что такое компьютерное зрение?"
    );

    return Results.Ok(new
    {
        huggingFaceResponse = result
    });
});

app.Run();
