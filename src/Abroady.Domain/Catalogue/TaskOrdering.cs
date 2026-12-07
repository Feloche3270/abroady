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
                Visit(byId[dependencyId]);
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