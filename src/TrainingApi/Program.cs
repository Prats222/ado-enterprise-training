using TrainingApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TaskStore>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/api/tasks", (string? status, TaskStore store) =>
{
    var tasks = store.GetAll();

    if (!string.IsNullOrWhiteSpace(status))
    {
        tasks = tasks.Where(task =>
            string.Equals(task.Status, status, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    return Results.Ok(tasks);
});

app.Run();
