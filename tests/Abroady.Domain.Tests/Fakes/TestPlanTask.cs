using System;
using System.Collections.Generic;
using System.Text;

using Abroady.Domain.Planning;
using Abroady.Domain.Profiles;

namespace Abroady.Domain.Tests.Fakes;

public static class TestPlanTask
{
    public static PlanTask CreatePlanTask(string id, PlanTaskStatus status, IReadOnlyList<string>? dependencies = null, DateOnly? dueDate = null)
    {
        PlanTask tasks = new(Id: id, Title: "Fake Title", Dependencies: dependencies ?? [], DueDate: dueDate, Status: status);
        return tasks;
    }
}