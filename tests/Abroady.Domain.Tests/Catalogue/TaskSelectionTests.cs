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
        TaskTemplate a = TestTemplates.CreateTaskTemplate("a");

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

        TaskTemplate a = TestTemplates.CreateTaskTemplate("a", conditions: [met, notMet]);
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

        TaskTemplate a = TestTemplates.CreateTaskTemplate("a", conditions: [met, notMet]);
        TaskTemplate b = TestTemplates.CreateTaskTemplate("b");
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

        TaskTemplate housing = TestTemplates.CreateTaskTemplate("housing");
        TaskTemplate workVisa = TestTemplates.CreateTaskTemplate("work-visa", dependencies: ["housing"], conditions: [notMet]);
        TaskTemplate taxCard = TestTemplates.CreateTaskTemplate("tax-card", dependencies: ["housing", "work-visa"]);
        List<TaskTemplate> tasks = [taxCard, housing, workVisa];
        RelocationProfile profile = TestProfiles.CreateProfile();

        IReadOnlyList<TaskTemplate> selected = TaskSelection.SelectApplicable(tasks, profile);
        var actual = selected.Select(task => task.Id);

        Assert.Equal(["housing", "tax-card"], actual);
    }
}