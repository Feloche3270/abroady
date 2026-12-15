using Abroady.Domain.Profiles;

namespace Abroady.Domain.Catalogue;

public static class TaskSelection
{
    public static IReadOnlyList<TaskTemplate> SelectApplicable(IReadOnlyCollection<TaskTemplate> templates, RelocationProfile profile)
    {
        IReadOnlyList<TaskTemplate> orderedTasks = TaskOrdering.Order(templates);

        List<TaskTemplate> applicable = orderedTasks
            .Where(template => template.Conditions.All(condition => condition.IsMetBy(profile)))
            .ToList();

        return applicable;
    }
}
