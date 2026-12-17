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
}