namespace Abroady.Domain.Catalogue;

public static class TaskOrdering
{
    public static IReadOnlyList<TaskTemplate> Order(IReadOnlyCollection<TaskTemplate> templates)
    {
        string message = "";
        var duplicates = templates
            .GroupBy(task => task.Id)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();

        message = string.Join(", ", duplicates);

        if (duplicates.Count > 0)
        {
            throw new InvalidCatalogueException($"ID duplicated: '{message}'.");
        }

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