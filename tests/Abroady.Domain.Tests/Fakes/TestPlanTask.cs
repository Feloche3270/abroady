using System;
using System.Collections.Generic;
using System.Text;

using Abroady.Domain.Planning;
using Abroady.Domain.Profiles;

namespace Abroady.Domain.Tests.Fakes;

public class TestPlanTask
{
    public static PlanTask CreatePlanTask(string id, PlanTaskStatus status, IReadOnlyList<string>? dependencies = null)
    {
        PlanTask Tasks = new(Id: id, Title: "Fake Title", Dependencies: dependencies ?? [], DueDate: new DateOnly(2027, 1, 10), Status: status);
        return Tasks;
    }
}
