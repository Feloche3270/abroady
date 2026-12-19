using System.Net.NetworkInformation;

using Abroady.Domain.Catalogue;

using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Abroady.Domain.Planning;

public record RelocationPlan(IReadOnlyList<PlanTask> Tasks)
{
    public RelocationPlan ChangeStatus(string taskId, PlanTaskStatus newStatus)
    {
        var target = FindTask(taskId);

        EnsureDependencyIsDone(target, newStatus);

        EnsureNoStartedDependents(target, newStatus);

        var newList = Tasks
            .Select(task => task.Id == taskId ? task with { Status = newStatus } : task)
            .ToList();

        return this with { Tasks = newList };
    }

    public IReadOnlyList<PlanTask> ReadyTasks()
    {
        IReadOnlyList<PlanTask> readyTasks = Tasks
            .Where(task => task.Status == PlanTaskStatus.ToDo && task.Dependencies.All(dependencyId => FindTask(dependencyId).Status == PlanTaskStatus.Done))
            .ToList();

        return readyTasks;
    }

    public IReadOnlyList<BlockedTask> BlockedTasks()
    {
        List<BlockedTask> blockedTasks = [];
        foreach (var task in Tasks)
        {
            List<string> blockingDependencies = [];
            if (task.Status != PlanTaskStatus.Done)
            {
                foreach (var dependency in task.Dependencies)
                {
                    var target = FindTask(dependency);
                    if (target.Status != PlanTaskStatus.Done)
                    {
                        blockingDependencies.Add(dependency);
                    }
                }
            }
            if (blockingDependencies.Count != 0)
            {
                blockedTasks.Add(new BlockedTask(task, blockingDependencies));
            }
        }

        return blockedTasks;
    }

    public IReadOnlyList<PlanTask> OverdueTasks(DateOnly today)
    {
        List<PlanTask> overdueTasks = [];
        foreach (var task in Tasks)
        {
            if (task.Status != PlanTaskStatus.Done && task.DueDate < today)
            {
                overdueTasks.Add(task);
            }
        }

        return overdueTasks;
    }

    private PlanTask FindTask(string taskId)
    {
        var target = Tasks.SingleOrDefault(task => task.Id == taskId);
        if (target is null)
        {
            throw new InvalidStatusTransitionException($"Task '{taskId}' is not in the plan.");
        }

        return target;
    }

    private void EnsureDependencyIsDone(PlanTask target, PlanTaskStatus newStatus)
    {
        if (newStatus == PlanTaskStatus.Done)
        {
            List<string> unfinishedDependencies = [];
            foreach (var dependencyId in target.Dependencies)
            {
                var taskDependency = FindTask(dependencyId);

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

    private void EnsureNoStartedDependents(PlanTask target, PlanTaskStatus newStatus)
    {
        if (target.Status == PlanTaskStatus.Done && newStatus != PlanTaskStatus.Done)
        {
            List<string> startedDependents = [];
            foreach (var task in Tasks)
            {
                if (task.Dependencies.Contains(target.Id) && task.Status != PlanTaskStatus.ToDo)
                {
                    startedDependents.Add(task.Id);
                }
            }
            if (startedDependents.Count > 0)
            {
                throw new InvalidStatusTransitionException($"Cannot reopen '{target.Id}': dependent tasks already started: {string.Join(", ", startedDependents)}.");
            }
        }
    }
}
