namespace Abroady.Domain.Catalogue;

public static class TaskOrdering
{
    public static IReadOnlyList<TaskTemplate> Order(IReadOnlyCollection<TaskTemplate> templates)
    {
        
        var duplicates = templates
            .GroupBy(task => task.Id)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();

        if (duplicates.Count > 0)
        {
            string message = string.Join(", ", duplicates);
            throw new InvalidCatalogueException($"ID duplicated: '{message}'.");
        }

        var byId = templates.ToDictionary(task => task.Id);

        List<TaskTemplate> results = [];
        HashSet<string> placed = [];
        List<string> path = []; 

        void Visit(TaskTemplate task)
        {
            if (placed.Contains(task.Id))
            {
                return;
            }

            path.Add(task.Id);

            foreach (string dependencyId in task.Dependencies)
            {
                if (!byId.TryGetValue(dependencyId, out var dependency))
                {
                    throw new InvalidCatalogueException($"Task '{task.Id}' depends on unknown task '{dependencyId}'.");
                }

                if (path.Contains(dependencyId))
                {
                    int start = path.IndexOf(dependencyId);
                    var cycleId = path.Skip(start).Append(dependencyId);

                    string message = string.Join(" -> ", cycleId);

                    throw new InvalidCatalogueException($"Dependency cycle detected: {message}.");
                }

                Visit(dependency);
            }

            results.Add(task);
            placed.Add(task.Id);
            path.RemoveAt(path.Count - 1);
        }

        foreach (TaskTemplate task in templates)
        {
            Visit(task);
        }

        return results;
    }
}