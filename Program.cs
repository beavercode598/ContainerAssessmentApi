var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/message", () => Results.Ok(new
{
    message = "Hello from ContainerAssessmentApi",
    serverTimeUtc = DateTime.UtcNow
}));

app.MapPost("/api/echo", (StudentRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest(new
        {
            error = "Name is required."
        });
    }

    return Results.Ok(new
    {
        originalName = request.Name,
        originalAge = request.Age,
        responseMessage = $"Hello, {request.Name}. Your request was received.",
        processedAtUtc = DateTime.UtcNow
    });
});

app.MapGet("/healthz", () => Results.Ok("Healthy"));

app.Run();

public class StudentRequest
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
}