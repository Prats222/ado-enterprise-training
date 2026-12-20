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

public record WorkTask(int Id, string Title, string Status, string Priority);

public sealed class TaskStore
{
    private readonly List<WorkTask> _tasks =
    [
        new(1, "Review pull request", "open", "high"),
        new(2, "Fix task search", "done", "medium"),
        new(3, "Update pipeline YAML", "open", "low")
    ];

    public List<WorkTask> GetAll() => _tasks.ToList();
}
