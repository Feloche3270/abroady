using System.CodeDom.Compiler;

using Abroady.Domain.Catalogue;
using Abroady.Domain.Profiles;

namespace Abroady.Domain.Planning;

public static class PlanGenerator
{
    public static RelocationPlan Generate(IReadOnlyCollection<TaskTemplate> templates, RelocationProfile profile)
    {
        var selectedTemplates = TaskSelection.SelectApplicable(templates, profile);

        HashSet<string> selectedIds = [];
        foreach (var task in selectedTemplates)
        {
            selectedIds.Add(task.Id);
        }

        var planTasks = selectedTemplates
            .Select(task => new PlanTask(
                task.Id,
                task.Title,
                task.Dependencies.Where(dependencyId => selectedIds.Contains(dependencyId)).ToList(),
                task.Deadline?.DueDateFor(profile)))
            .ToList();

        var relocationPlan = new RelocationPlan(planTasks);
        return relocationPlan;
    }
}
