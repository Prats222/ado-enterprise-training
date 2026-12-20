using TrainingApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TaskStore>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/api/tasks", (string? status, TaskStore store) =>
{
    var tasks = TaskFilter.ByStatus(store.GetAll(), status);

    return Results.Ok(tasks);
});

app.Run();
