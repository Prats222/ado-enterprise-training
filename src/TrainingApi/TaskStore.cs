namespace TrainingApi;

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
