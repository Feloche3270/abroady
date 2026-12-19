using System;
using System.Collections.Generic;
using System.Text;

using Abroady.Domain.Catalogue;
using Abroady.Domain.Planning;
using Abroady.Domain.Profiles;
using Abroady.Domain.Tests.Fakes;

using Microsoft.VisualBasic;

namespace Abroady.Domain.Tests.Planning;

public class RelocationPlanTests
{
    [Fact]
    public void ChangeStatus_AllowedChange_UpdatesStatus()
    {
        var plan = new RelocationPlan([TestPlanTask.CreatePlanTask("a", PlanTaskStatus.ToDo)]);
        var newPlan = plan.ChangeStatus("a", PlanTaskStatus.InProgress);
        var actual = newPlan.Tasks.Single(task => task.Id == "a");

        Assert.Equal("a", actual.Id);
        Assert.Equal(PlanTaskStatus.InProgress, actual.Status);
    }

    [Fact]
    public void ChangeStatus_CompleteWithDependencyNotDone_Throws()
    {
        var plan = new RelocationPlan([TestPlanTask.CreatePlanTask("a", PlanTaskStatus.ToDo, ["notDone"]), TestPlanTask.CreatePlanTask("notDone", PlanTaskStatus.InProgress)]);

        var exception = Assert.Throws<InvalidStatusTransitionException>(() => plan.ChangeStatus("a", PlanTaskStatus.Done));

        Assert.Contains("notDone", exception.Message);
    }

    [Fact]
    public void ChangeStatus_CompleteWithDependenciesDone_UpdatesStatus()
    {
        var plan = new RelocationPlan([TestPlanTask.CreatePlanTask("a", PlanTaskStatus.ToDo, ["done"]), TestPlanTask.CreatePlanTask("done", PlanTaskStatus.Done)]);

        var newPlan = plan.ChangeStatus("a", PlanTaskStatus.Done);
        var actual = newPlan.Tasks.Single(task => task.Id == "a");

        Assert.Equal("a", actual.Id);
        Assert.Equal(PlanTaskStatus.Done, actual.Status);
    }

    [Fact]
    public void ChangeStatus_StartWithDependencyNotDone_UpdatesStatus()
    {
        var plan = new RelocationPlan([TestPlanTask.CreatePlanTask("a", PlanTaskStatus.ToDo, ["notDone"]), TestPlanTask.CreatePlanTask("notDone", PlanTaskStatus.InProgress)]);

        var newPlan = plan.ChangeStatus("a", PlanTaskStatus.InProgress);
        var actual = newPlan.Tasks.Single(task => task.Id == "a");

        Assert.Equal("a", actual.Id);
        Assert.Equal(PlanTaskStatus.InProgress, actual.Status);
    }

    [Fact]
    public void ChangeStatus_ReopenWithDependentStarted_Throws()
    {
        var plan = new RelocationPlan([TestPlanTask.CreatePlanTask("inProgress", PlanTaskStatus.InProgress, ["done"]), TestPlanTask.CreatePlanTask("done", PlanTaskStatus.Done)]);

        var exception = Assert.Throws<InvalidStatusTransitionException>(() => plan.ChangeStatus("done", PlanTaskStatus.InProgress));

        Assert.Contains("inProgress", exception.Message);
    }

    [Fact]
    public void ChangeStatus_ReopenWithDependentsToDo_UpdatesStatus()
    {
        var plan = new RelocationPlan([TestPlanTask.CreatePlanTask("toDo", PlanTaskStatus.ToDo, ["done"]), TestPlanTask.CreatePlanTask("done", PlanTaskStatus.Done)]);

        var newPlan = plan.ChangeStatus("done", PlanTaskStatus.InProgress);
        var actual = newPlan.Tasks.Single(task => task.Id == "done");

        Assert.Equal("done", actual.Id);
        Assert.Equal(PlanTaskStatus.InProgress, actual.Status);
    }

    [Fact]
    public void ChangeStatus_UnknownTask_Throws()
    {
        var plan = new RelocationPlan([TestPlanTask.CreatePlanTask("a", PlanTaskStatus.ToDo, ["notDone"]), TestPlanTask.CreatePlanTask("notDone", PlanTaskStatus.InProgress)]);

        var exception = Assert.Throws<InvalidStatusTransitionException>(() => plan.ChangeStatus("b", PlanTaskStatus.Done));

        Assert.Contains("b", exception.Message);
    }

    [Fact]
    public void ReadyTasks_ReadyTask_ListReadyTask()
    {
        var plan = new RelocationPlan([
            TestPlanTask.CreatePlanTask("toDo", PlanTaskStatus.ToDo, ["done"]),
            TestPlanTask.CreatePlanTask("done", PlanTaskStatus.Done),
            TestPlanTask.CreatePlanTask("toDo2", PlanTaskStatus.ToDo, ["inProgress"]),
            TestPlanTask.CreatePlanTask("inProgress", PlanTaskStatus.InProgress)]
            );

        var readyTasks = plan.ReadyTasks();

        Assert.Equal(["toDo"], readyTasks.Select(task => task.Id));
    }

    [Fact]
    public void BlockedTasks_UnfinishedDependency_ReturnsTaskWithDependency()
    {
        var plan = new RelocationPlan([
            TestPlanTask.CreatePlanTask("toDo", PlanTaskStatus.ToDo, ["inProgress"]),
            TestPlanTask.CreatePlanTask("inProgress", PlanTaskStatus.InProgress)]
            );

        var blockedTasks = plan.BlockedTasks();
        var blocked = blockedTasks.Single(task => task.PlanTask.Id == "toDo");

        Assert.Equal(["toDo"], blockedTasks.Select(task => task.PlanTask.Id));
        Assert.Equal(["inProgress"], blocked.BlockingDependencies);
    }

    [Fact]
    public void BlockedTasks_SomeDependenciesDone_ListsOnlyUnfinishedOnes()
    {
        var plan = new RelocationPlan([
            TestPlanTask.CreatePlanTask("toDo", PlanTaskStatus.ToDo, ["inProgress", "inProgress2", "done"]),
            TestPlanTask.CreatePlanTask("inProgress", PlanTaskStatus.InProgress),
            TestPlanTask.CreatePlanTask("inProgress2", PlanTaskStatus.InProgress),
            TestPlanTask.CreatePlanTask("done", PlanTaskStatus.Done)]
            );

        var blockedTasks = plan.BlockedTasks();
        var blocked = blockedTasks.Single(task => task.PlanTask.Id == "toDo");

        Assert.Equal(["toDo"], blockedTasks.Select(task => task.PlanTask.Id));
        Assert.Equal(["inProgress", "inProgress2"], blocked.BlockingDependencies);
    }

    [Fact]
    public void BlockedTasks_DependenciesDone_ReturnsNoBlockedTask()
    {
        var plan = new RelocationPlan([
            TestPlanTask.CreatePlanTask("toDo", PlanTaskStatus.ToDo, ["done"]),
            TestPlanTask.CreatePlanTask("done", PlanTaskStatus.Done)]
            );

        var blockedTasks = plan.BlockedTasks();

        Assert.Empty(blockedTasks);
    }

    [Fact]
    public void BlockedTasks_DependenciesNotDoneTaskDone_ReturnsNoBlockedTask()
    {
        var plan = new RelocationPlan([
            TestPlanTask.CreatePlanTask("done", PlanTaskStatus.Done, ["toDo"]),
            TestPlanTask.CreatePlanTask("toDo", PlanTaskStatus.ToDo)]
            );

        var blockedTasks = plan.BlockedTasks();

        Assert.Empty(blockedTasks);
    }

    [Fact]
    public void OverdueTasks_DueYesterdayNotDone_IsOverdue()
    {
        DateOnly dueDate = new DateOnly(2026, 12, 18);
        DateOnly today = new DateOnly(2026, 12, 19);
        var plan = new RelocationPlan([
            TestPlanTask.CreatePlanTask("toDo", PlanTaskStatus.ToDo, dueDate: dueDate)
            ]);

        var overdueTasks = plan.OverdueTasks(today);

        Assert.Equal(["toDo"], overdueTasks.Select(task => task.Id));
    }

    [Fact]
    public void OverdueTasks_DueToday_IsNotOverdue()
    {
        DateOnly dueDate = new DateOnly(2026, 12, 19);
        DateOnly today = new DateOnly(2026, 12, 19);
        var plan = new RelocationPlan([
            TestPlanTask.CreatePlanTask("toDo", PlanTaskStatus.ToDo, dueDate: dueDate)
            ]);

        var overdueTasks = plan.OverdueTasks(today);

        Assert.Empty(overdueTasks);
    }

    [Fact]
    public void OverdueTasks_DueYesterdayDone_IsNotOverdue()
    {
        DateOnly dueDate = new DateOnly(2026, 12, 18);
        DateOnly today = new DateOnly(2026, 12, 19);
        var plan = new RelocationPlan([
            TestPlanTask.CreatePlanTask("done", PlanTaskStatus.Done, dueDate: dueDate)
            ]);

        var overdueTasks = plan.OverdueTasks(today);

        Assert.Empty(overdueTasks);
    }

    [Fact]
    public void OverdueTasks_NoDueDate_IsNotOverdue()
    {
        DateOnly today = new DateOnly(2026, 12, 19);
        var plan = new RelocationPlan([
            TestPlanTask.CreatePlanTask("toDo", PlanTaskStatus.ToDo)
            ]);

        var overdueTasks = plan.OverdueTasks(today);

        Assert.Empty(overdueTasks);
    }
}