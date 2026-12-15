using Abroady.Domain.Catalogue;
namespace Abroady.Domain.Tests.Catalogue;

public class TaskOrderingTests
{
    [Fact]
    public void Order_TaskDependsOnAnother_DependencyComesFirst()
    {
        TaskTemplate a = new("a", "Task A", [], []);
        TaskTemplate b = new("b", "Task B", ["a"], []);

        List<TaskTemplate> tasks = [b, a];
        IReadOnlyList<TaskTemplate> ordered = TaskOrdering.Order(tasks);
        var actual = ordered.Select(task => task.Id);

        Assert.Equal(["a", "b"], actual);
    }

    [Fact]
    public void Order_ChainOfDependencies_DeepestDependencyComesFirst()
    {
        TaskTemplate a = new("a", "Task A", [], []);
        TaskTemplate b = new("b", "Task B", ["a"], []);
        TaskTemplate c = new("c", "Task C", ["b"], []);

        List<TaskTemplate> tasks = [c, b, a];
        IReadOnlyList<TaskTemplate> ordered = TaskOrdering.Order(tasks);
        var actual = ordered.Select(task => task.Id);

        Assert.Equal(["a", "b", "c"], actual);
    }

    [Fact]
    public void Order_TwoTasksDependOnSameTask_EachTaskComesAfterItsDependencies()
    {
        TaskTemplate a = new("a", "Task A", [], []);
        TaskTemplate b = new("b", "Task B", ["a"], []);
        TaskTemplate c = new("c", "Task C", ["b"], []);
        TaskTemplate d = new("d", "Task D", ["b"], []);

        List<TaskTemplate> tasks = [c, b, a, d];
        IReadOnlyList<TaskTemplate> ordered = TaskOrdering.Order(tasks);
        var actual = ordered.Select(task => task.Id).ToList();

        Assert.Equal(tasks.Count, ordered.Count);

        foreach (var task in tasks)
        {
            foreach (var dependencyId in task.Dependencies)
            {
                Assert.True(actual.IndexOf(task.Id) > actual.IndexOf(dependencyId));
            }
        }
    }

    [Fact]
    public void Order_NoDependencies_KeepsInputOrder()
    {
        TaskTemplate a = new("a", "Task A", [], []);
        TaskTemplate b = new("b", "Task B", [], []);
        TaskTemplate c = new("c", "Task C", [], []);
        TaskTemplate d = new("d", "Task D", [], []);

        List<TaskTemplate> tasks = [c, b, a, d];
        IReadOnlyList<TaskTemplate> ordered = TaskOrdering.Order(tasks);
        var actual = ordered.Select(task => task.Id);

        Assert.Equal(["c", "b", "a", "d"], actual);
    }

    [Fact]
    public void Order_EmptyInput_ReturnsEmpty()
    {
        List<TaskTemplate> tasks = [];
        IReadOnlyList<TaskTemplate> ordered = TaskOrdering.Order(tasks);
        var actual = ordered.Select(task => task.Id);

        Assert.Equal([], actual);
    }

    [Fact]
    public void Order_DependencyOnUnknownTask_ThrowsWithMissingId()
    {
        TaskTemplate a = new("a", "Task A", [], []);
        TaskTemplate b = new("b", "Task B", ["missing"], []);
        List<TaskTemplate> tasks = [b, a];

        var exception = Assert.Throws<InvalidCatalogueException>(() => TaskOrdering.Order(tasks));

        Assert.Contains("missing", exception.Message);
    }

    [Fact]
    public void Order_DuplicateIds_ThrowsWithDuplicateId()
    {
        TaskTemplate a = new("a", "Task A", [], []);
        TaskTemplate b = new("a", "Task B", [], []);
        TaskTemplate c = new("cpr-number", "Task C", [], []);
        TaskTemplate d = new("cpr-number", "Task D", [], []);
        List<TaskTemplate> tasks = [b, a, c, d];

        var exception = Assert.Throws<InvalidCatalogueException>(() => TaskOrdering.Order(tasks));

        Assert.Contains("cpr-number", exception.Message);
    }

    [Fact]
    public void Order_DependencyCycle_ThrowsWithCycleTasks()
    {
        TaskTemplate a = new("cpr-number", "Task A", ["dicit"], []);
        TaskTemplate b = new("dicit", "Task B", ["cpr-number"], []);


        List<TaskTemplate> tasks = [b, a];

        var exception = Assert.Throws<InvalidCatalogueException>(() => TaskOrdering.Order(tasks));

        Assert.Contains("cpr-number", exception.Message);
        Assert.Contains("dicit", exception.Message);
    }
}