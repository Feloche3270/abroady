using Abroady.Domain.Catalogue;
using Abroady.Domain.Catalogue.Conditions;
using Abroady.Domain.Profiles;
using Abroady.Domain.Tests.Fakes;

using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Abroady.Domain.Tests.Catalogue;

public class TaskSelectionTests
{
    [Fact]
    public void SelectApplicable_TemplateWithoutCondtitions_IsSelected()
    {
        TaskTemplate a = new("a", "Task A", [], []);
        List<TaskTemplate> tasks = [a];
        RelocationProfile profile = TestProfiles.CreateProfile(isEuCitizen: true);


        IReadOnlyList<TaskTemplate> selected = TaskSelection.SelectApplicable(tasks, profile);
        var actual = selected.Select(task => task.Id);

        Assert.Equal(["a"], actual);

    }

    [Fact]
    public void SelectApplicable_AllConditionsMet_IsSelected()
    {
        FakeCondition met = new(IsMet: true);
        FakeCondition notMet = new(IsMet: true);
        TaskTemplate a = new("a", "Task A", [], [met, notMet]);
        List<TaskTemplate> tasks = [a];
        RelocationProfile profile = TestProfiles.CreateProfile();

        IReadOnlyList<TaskTemplate> selected = TaskSelection.SelectApplicable(tasks, profile);
        var actual = selected.Select(task => task.Id);

        Assert.Equal(["a"], actual);
    }

    [Fact]
    public void SelectApplicable_OneConditionNotMet_IsNotSelected()
    {
        FakeCondition met = new(IsMet: true);
        FakeCondition notMet = new(IsMet: false);
        TaskTemplate a = new("a", "Task A", [], [met, notMet]);
        TaskTemplate b = new("b", "Task B", [], []);
        List<TaskTemplate> tasks = [a, b];
        RelocationProfile profile = TestProfiles.CreateProfile();

        IReadOnlyList<TaskTemplate> selected = TaskSelection.SelectApplicable(tasks, profile);
        var actual = selected.Select(task => task.Id);

        Assert.Equal(["b"], actual);
    }

    // Guards the design: order the full catalogue first, then filter.
    // Filtering first would make "work-visa" an unknown dependency of "tax-card".

    [Fact]
    public void SelectApplicable_DependencyNotApplicable_DependencyIgnored()
    {
        FakeCondition notMet = new(IsMet: false);
        TaskTemplate housing = new("housing", "Find a house", [], []);
        TaskTemplate workVisa = new("work-visa", "Get the work visa", ["housing"], [notMet]);
        TaskTemplate taxCard = new("tax-card", "Get the tax card", ["housing", "work-visa"], []);
        List<TaskTemplate> tasks = [taxCard, housing, workVisa];
        RelocationProfile profile = TestProfiles.CreateProfile();

        IReadOnlyList<TaskTemplate> selected = TaskSelection.SelectApplicable(tasks, profile);
        var actual = selected.Select(task => task.Id);

        Assert.Equal(["housing", "tax-card"], actual);
    }
}