namespace TrainingApi;

public static class TaskFilter
{
    public static List<WorkTask> ByStatus(
        IEnumerable<WorkTask> tasks,
        string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return tasks.ToList();

        return tasks
            .Where(task => string.Equals(
                task.Status,
                status,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
