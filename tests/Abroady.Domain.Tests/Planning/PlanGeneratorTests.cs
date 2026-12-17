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
        TaskTemplate a = new("a", "Task A", [], []);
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
        TaskTemplate a = new("a", "Task A", [], [], deadline);
        List<TaskTemplate> tasks = [a];
        RelocationProfile profile = TestProfiles.CreateProfile(arrivalDate: arrivalDate);

        var plan = PlanGenerator.Generate(tasks, profile);
        var actual = plan.Tasks.Single(task => task.Id == "a");

        Assert.Equal(new DateOnly(2027, 1, 15), actual.DueDate);
    }

    [Fact]
    public void Generate_TaskWithoutDeadlineRule_HasNoDueDate()
    {
        TaskTemplate a = new("a", "Task A", [], []);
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
        TaskTemplate housing = new("housing", "Housing", [], []);
        TaskTemplate workVisa = new("work-visa", "Work visa", [], [notMet]);
        TaskTemplate taxCard = new("tax-card", "Tax card", ["housing", "work-visa"], []);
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
        TaskTemplate a = new("a", "Task A", [], [], deadlineA);
        TaskTemplate b = new("b", "Task B", ["a"], [], deadlineB);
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
        TaskTemplate c = new("c", "Task C", [], [], deadlineC);
        TaskTemplate b = new("b", "Task B", ["c"], [], deadlineB);
        TaskTemplate a = new("a", "Task A", ["b"], [], deadlineA);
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
        TaskTemplate a = new("a", "Task A", [], [], deadlineA);
        TaskTemplate b = new("b", "Task B", ["a"], [], deadlineB);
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
        TaskTemplate a = new("a", "Task A", [], [], deadlineA);
        TaskTemplate b = new("b", "Task B", ["a"], [], deadlineB);
        TaskTemplate c = new("c", "Task C", ["a"], [], deadlineC);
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
        TaskTemplate a = new("a", "Task A", [], []);
        TaskTemplate b = new("b", "Task B", ["a"], [], deadlineB);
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
        TaskTemplate a = new("a", "Task A", [], [], deadlineA);
        TaskTemplate b = new("b", "Task B", ["a"], []);
        List<TaskTemplate> tasks = [a, b];
        RelocationProfile profile = TestProfiles.CreateProfile();

        var plan = PlanGenerator.Generate(tasks, profile);
        var actual = plan.Tasks.Single(task => task.Id == "b");
        var actualA = plan.Tasks.Single(task => task.Id == "a");

        Assert.Null(actual.DueDate);
        Assert.Equal(new DateOnly(2026, 12, 25), actualA.DueDate);
    }
}