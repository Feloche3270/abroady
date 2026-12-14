using Abroady.Domain.Catalogue;
using Abroady.Domain.Catalogue.Conditions;
using Abroady.Domain.Profiles;
using Abroady.Domain.Tests.Fakes;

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
}
