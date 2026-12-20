using TrainingApi;
using Xunit;

public class TaskStoreTests
{
    [Fact]
    public void GetAll_ReturnsSeededTasks()
    {
        var store = new TaskStore();

        var tasks = store.GetAll();

        Assert.Equal(3, tasks.Count);
    }

    [Fact]
    public void GetAll_ContainsOnlyOpenTasks_WhenFiltered()
    {
        var store = new TaskStore();

        var openTasks = store.GetAll()
            .Where(task => task.Status == "open")
            .ToList();

        Assert.All(openTasks, task => Assert.Equal("open", task.Status));
        Assert.Equal(2, openTasks.Count);
    }

    [Fact]
    public void GetAll_ReturnsTasksWithPriority()
    {
        var store = new TaskStore();

        Assert.All(store.GetAll(), task =>
            Assert.Contains(task.Priority, new[] { "low", "medium", "high" }));
    }
}
