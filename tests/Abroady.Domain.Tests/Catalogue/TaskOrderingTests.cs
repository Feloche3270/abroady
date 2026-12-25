using Abroady.Domain.Catalogue;
using Abroady.Domain.Tests.Fakes;
namespace Abroady.Domain.Tests.Catalogue;

public class TaskOrderingTests
{
    [Fact]
    public void Order_TaskDependsOnAnother_DependencyComesFirst()
    {
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a");
        TaskTemplate b = TestTemplates.CreateTaskTemplate("b", dependencies: ["a"]);

        List<TaskTemplate> tasks = [b, a];
        IReadOnlyList<TaskTemplate> ordered = TaskOrdering.Order(tasks);
        var actual = ordered.Select(task => task.Id);

        Assert.Equal(["a", "b"], actual);
    }

    [Fact]
    public void Order_ChainOfDependencies_DeepestDependencyComesFirst()
    {
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a");
        TaskTemplate b = TestTemplates.CreateTaskTemplate("b", dependencies: ["a"]);
        TaskTemplate c = TestTemplates.CreateTaskTemplate("c", dependencies: ["b"]);

        List<TaskTemplate> tasks = [c, b, a];
        IReadOnlyList<TaskTemplate> ordered = TaskOrdering.Order(tasks);
        var actual = ordered.Select(task => task.Id);

        Assert.Equal(["a", "b", "c"], actual);
    }

    [Fact]
    public void Order_TwoTasksDependOnSameTask_EachTaskComesAfterItsDependencies()
    {
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a");
        TaskTemplate b = TestTemplates.CreateTaskTemplate("b", dependencies: ["a"]);
        TaskTemplate c = TestTemplates.CreateTaskTemplate("c", dependencies: ["b"]);
        TaskTemplate d = TestTemplates.CreateTaskTemplate("d", dependencies: ["b"]);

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
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a");
        TaskTemplate b = TestTemplates.CreateTaskTemplate("b");
        TaskTemplate c = TestTemplates.CreateTaskTemplate("c");
        TaskTemplate d = TestTemplates.CreateTaskTemplate("d");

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
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a");
        TaskTemplate b = TestTemplates.CreateTaskTemplate("b", dependencies: ["missing"]);

        List<TaskTemplate> tasks = [b, a];

        var exception = Assert.Throws<InvalidCatalogueException>(() => TaskOrdering.Order(tasks));

        Assert.Contains("missing", exception.Message);
    }

    [Fact]
    public void Order_DuplicateIds_ThrowsWithDuplicateId()
    {
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a");
        TaskTemplate b = TestTemplates.CreateTaskTemplate("a");
        TaskTemplate c = TestTemplates.CreateTaskTemplate("cpr-number");
        TaskTemplate d = TestTemplates.CreateTaskTemplate("cpr-number");

        List<TaskTemplate> tasks = [b, a, c, d];

        var exception = Assert.Throws<InvalidCatalogueException>(() => TaskOrdering.Order(tasks));

        Assert.Contains("cpr-number", exception.Message);
    }

    [Fact]
    public void Order_DependencyCycle_ThrowsWithCycleTasks()
    {
        TaskTemplate a = TestTemplates.CreateTaskTemplate("cpr-number", dependencies: ["dicit"]);
        TaskTemplate b = TestTemplates.CreateTaskTemplate("dicit", dependencies: ["cpr-number"]);

        List<TaskTemplate> tasks = [b, a];

        var exception = Assert.Throws<InvalidCatalogueException>(() => TaskOrdering.Order(tasks));

        Assert.Contains("cpr-number", exception.Message);
        Assert.Contains("dicit", exception.Message);
    }
}