using System.CodeDom.Compiler;
using System.Numerics;
using System.Runtime.InteropServices;

using Abroady.Domain.Catalogue;
using Abroady.Domain.Profiles;

using Microsoft.VisualBasic;

namespace Abroady.Domain.Planning;

public static class PlanGenerator
{
    public static RelocationPlan Generate(IReadOnlyCollection<TaskTemplate> templates, RelocationProfile profile)
    {
        var selectedTemplates = TaskSelection.SelectApplicable(templates, profile);

        HashSet<string> selectedIds = [];
        Dictionary<string, DateOnly?> dueDates = new Dictionary<string, DateOnly?>();
        foreach (var task in selectedTemplates)
        {
            selectedIds.Add(task.Id);
            dueDates.Add(task.Id, task.Deadline?.DueDateFor(profile));
        }

        //Date adjustment
        for (int i = selectedTemplates.Count - 1; i >= 0; i--)
        {
            var task = selectedTemplates[i];
            var taskDate = dueDates[task.Id];
            if (taskDate == null)
            {
                continue;
            }

            foreach (var dependencyId in task.Dependencies)
            {
                if (!selectedIds.Contains(dependencyId))
                {
                    continue;
                }
                if (dueDates[dependencyId] == null || dueDates[dependencyId] > taskDate)
                {
                    dueDates[dependencyId] = taskDate;
                }
            }
        }

        var planTasks = selectedTemplates
            .Select(task => new PlanTask(
                task.Id,
                task.Title,
                task.Dependencies.Where(dependencyId => selectedIds.Contains(dependencyId)).ToList(),
                dueDates[task.Id],
                default(PlanTaskStatus)))
            .ToList();

        var relocationPlan = new RelocationPlan(planTasks);
        return relocationPlan;
    }
}
