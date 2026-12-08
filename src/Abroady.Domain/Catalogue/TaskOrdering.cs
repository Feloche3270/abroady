namespace Abroady.Domain.Catalogue;

public static class TaskOrdering
{
    public static IReadOnlyList<TaskTemplate> Order(IReadOnlyCollection<TaskTemplate> templates)
    {
        var byId = templates.ToDictionary(task => task.Id);

        List<TaskTemplate> results = [];
        HashSet<string> placed = [];

        void Visit(TaskTemplate task)
        {
            if (placed.Contains(task.Id))
            {
                return;
            }

            foreach (string dependencyId in task.Dependencies)
            {
                if (!byId.TryGetValue(dependencyId, out var dependency))
                {
                    throw new InvalidCatalogueException($"Task '{task.Id}' depends on unknown task '{dependencyId}'.");
                }

                Visit(dependency);
            }

            results.Add(task);
            placed.Add(task.Id);
        }

        foreach (TaskTemplate task in templates)
        {
            Visit(task);
        }

        return results;
    }
}