using System.Numerics;

using Abroady.Domain.Catalogue;
using Abroady.Domain.Catalogue.Deadlines;
using Abroady.Domain.Planning;
using Abroady.Domain.Profiles;
using Abroady.Domain.Tests.Fakes;

namespace Abroady.Domain.Tests.Planning;

public class PlanGeneratorTests
{
    [Fact]
    public void Generate_SelectedTask_CopiesIdAndTitle()
    {
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a", title: "Task A");
        List<TaskTemplate> tasks = [a];
        RelocationProfile profile = TestProfiles.CreateProfile();

        var plan = PlanGenerator.Generate(tasks, profile);
        var actual = plan.Tasks.Single(task => task.Id == "a");

        Assert.Equal("a", actual.Id);
        Assert.Equal("Task A", actual.Title);

    }

    [Fact]
    public void Generate_TaskWithDeadlineRule_GetsComputedDueDate()
    {
        DateOnly arrivalDate = new DateOnly(2027, 1, 10);
        ArrivalDeadline deadline = new(5);
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a", deadline: deadline);
        List<TaskTemplate> tasks = [a];
        RelocationProfile profile = TestProfiles.CreateProfile(arrivalDate: arrivalDate);

        var plan = PlanGenerator.Generate(tasks, profile);
        var actual = plan.Tasks.Single(task => task.Id == "a");

        Assert.Equal(new DateOnly(2027, 1, 15), actual.DueDate);
    }

    [Fact]
    public void Generate_TaskWithoutDeadlineRule_HasNoDueDate()
    {
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a");
        List<TaskTemplate> tasks = [a];
        RelocationProfile profile = TestProfiles.CreateProfile();

        var plan = PlanGenerator.Generate(tasks, profile);
        var actual = plan.Tasks.Single(task => task.Id == "a");

        Assert.Null(actual.DueDate);
    }

    [Fact]
    public void Generate_DependencyNotApplicable_RemovedFromPlanTask()
    {
        FakeCondition notMet = new(IsMet: false);
        TaskTemplate housing = TestTemplates.CreateTaskTemplate("housing");
        TaskTemplate workVisa = TestTemplates.CreateTaskTemplate("work-visa", conditions: [notMet]);
        TaskTemplate taxCard = TestTemplates.CreateTaskTemplate("tax-card", dependencies: ["housing", "work-visa"]);
        List<TaskTemplate> tasks = [housing, workVisa, taxCard];
        RelocationProfile profile = TestProfiles.CreateProfile();

        var plan = PlanGenerator.Generate(tasks, profile);
        var actual = plan.Tasks.Single(task => task.Id == "tax-card");

        Assert.Equal(["housing"], actual.Dependencies);
    }

    [Fact]
    public void Generate_DependencyDueLater_TakesTaskDueDate()
    {
        FixedDateDeadline deadlineA = new(new DateOnly(2027, 1, 1));
        FixedDateDeadline deadlineB = new(new DateOnly(2026, 12, 25));
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a", deadline: deadlineA);
        TaskTemplate b = TestTemplates.CreateTaskTemplate("b", dependencies: ["a"], deadline: deadlineB);
        List<TaskTemplate> tasks = [a, b];
        RelocationProfile profile = TestProfiles.CreateProfile();

        var plan = PlanGenerator.Generate(tasks, profile);
        var actual = plan.Tasks.Single(task => task.Id == "a");

        Assert.Equal(new DateOnly(2026, 12, 25), actual.DueDate);
    }

    [Fact]
    public void Generate_ChainOfDependencies_AdjustedTransitively()
    {
        FixedDateDeadline deadlineA = new(new DateOnly(2026, 12, 25));
        FixedDateDeadline deadlineB = new(new DateOnly(2027, 1, 1));
        FixedDateDeadline deadlineC = new(new DateOnly(2026, 12, 28));
        TaskTemplate c = TestTemplates.CreateTaskTemplate("c", deadline: deadlineC);
        TaskTemplate b = TestTemplates.CreateTaskTemplate("b", dependencies: ["c"], deadline: deadlineB);
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a", dependencies: ["b"], deadline: deadlineA);
        List<TaskTemplate> tasks = [a, b, c];
        RelocationProfile profile = TestProfiles.CreateProfile();

        var plan = PlanGenerator.Generate(tasks, profile);
        var actualC = plan.Tasks.Single(task => task.Id == "c");
        var actualB = plan.Tasks.Single(task => task.Id == "b");

        Assert.Equal(new DateOnly(2026, 12, 25), actualC.DueDate);
        Assert.Equal(new DateOnly(2026, 12, 25), actualB.DueDate);
    }

    [Fact]
    public void Generate_DependencyAlreadyEarlier_KeepsItsDueDate()
    {
        FixedDateDeadline deadlineA = new(new DateOnly(2026, 12, 20));
        FixedDateDeadline deadlineB = new(new DateOnly(2026, 12, 25));
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a", deadline: deadlineA);
        TaskTemplate b = TestTemplates.CreateTaskTemplate("b", dependencies: ["a"], deadline: deadlineB);
        List<TaskTemplate> tasks = [a, b];
        RelocationProfile profile = TestProfiles.CreateProfile();

        var plan = PlanGenerator.Generate(tasks, profile);
        var actual = plan.Tasks.Single(task => task.Id == "a");

        Assert.Equal(new DateOnly(2026, 12, 20), actual.DueDate);
    }

    [Fact]
    public void Generate_SeveralDependents_DependencyTakesEarliest()
    {
        FixedDateDeadline deadlineA = new(new DateOnly(2027, 1, 1));
        FixedDateDeadline deadlineB = new(new DateOnly(2026, 12, 25));
        FixedDateDeadline deadlineC = new(new DateOnly(2026, 12, 22));
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a", deadline: deadlineA);
        TaskTemplate b = TestTemplates.CreateTaskTemplate("b", dependencies: ["a"], deadline: deadlineB);
        TaskTemplate c = TestTemplates.CreateTaskTemplate("c", dependencies: ["a"], deadline: deadlineC);
        List<TaskTemplate> tasks = [a, b, c];
        RelocationProfile profile = TestProfiles.CreateProfile();

        var plan = PlanGenerator.Generate(tasks, profile);
        var actual = plan.Tasks.Single(task => task.Id == "a");

        Assert.Equal(new DateOnly(2026, 12, 22), actual.DueDate);
    }

    [Fact]
    public void Generate_DependencyWithoutDueDate_TakesTaskDueDate()
    {
        FixedDateDeadline deadlineB = new(new DateOnly(2026, 12, 25));
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a");
        TaskTemplate b = TestTemplates.CreateTaskTemplate("b", dependencies: ["a"], deadline: deadlineB);
        List<TaskTemplate> tasks = [a, b];
        RelocationProfile profile = TestProfiles.CreateProfile();

        var plan = PlanGenerator.Generate(tasks, profile);
        var actual = plan.Tasks.Single(task => task.Id == "a");

        Assert.Equal(new DateOnly(2026, 12, 25), actual.DueDate);
    }

    [Fact]
    public void Generate_TaskWithoutDueDate_StaysWithoutDueDate()
    {
        FixedDateDeadline deadlineA = new(new DateOnly(2026, 12, 25));
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a", deadline: deadlineA);
        TaskTemplate b = TestTemplates.CreateTaskTemplate("b", dependencies: ["a"]);
        List<TaskTemplate> tasks = [a, b];
        RelocationProfile profile = TestProfiles.CreateProfile();

        var plan = PlanGenerator.Generate(tasks, profile);
        var actual = plan.Tasks.Single(task => task.Id == "b");
        var actualA = plan.Tasks.Single(task => task.Id == "a");

        Assert.Null(actual.DueDate);
        Assert.Equal(new DateOnly(2026, 12, 25), actualA.DueDate);
    }
}