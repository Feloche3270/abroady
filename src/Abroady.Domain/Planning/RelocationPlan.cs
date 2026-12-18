using System.Net.NetworkInformation;

namespace Abroady.Domain.Planning;

public record RelocationPlan(IReadOnlyList<PlanTask> Tasks)
{
    private void EnsureDependencyIsDone(PlanTask target, PlanTaskStatus newStatus)
    {
        if (newStatus == PlanTaskStatus.Done)
        {
            List<string> unfinishedDependencies = [];
            foreach (var dependencyId in target.Dependencies)
            {
                var taskDependency = Tasks.Single(task => task.Id == dependencyId);
                if (taskDependency.Status != PlanTaskStatus.Done)
                {
                    unfinishedDependencies.Add(dependencyId);
                }
            }
            if (unfinishedDependencies.Count > 0)
            {
                throw new InvalidStatusTransitionException($"Cannot complete '{target.Id}': dependencies not done: {string.Join(", ", unfinishedDependencies)}.");
            }

        }
    }
    public RelocationPlan ChangeStatus(string taskId, PlanTaskStatus newStatus)
    {
        var target = Tasks.SingleOrDefault(task => task.Id == taskId);

        if (target == null)
        {
            throw new InvalidStatusTransitionException($"Task '{taskId} is not in the plan.");
        }

        EnsureDependencyIsDone(target, newStatus);

        var newList = Tasks
            .Select(task => task.Id == taskId ? task with { Status = newStatus } : task)
            .ToList();

        return this with { Tasks = newList };
    }
}
