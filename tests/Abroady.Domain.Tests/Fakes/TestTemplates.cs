using Abroady.Domain.Catalogue;
using Abroady.Domain.Catalogue.Conditions;
using Abroady.Domain.Catalogue.Deadlines;

namespace Abroady.Domain.Tests.Fakes;

public static class TestTemplates
{
    public static TaskTemplate CreateTaskTemplate(
        string id,
        IReadOnlyList<string>? dependencies = null,
        IReadOnlyList<ICondition>? conditions = null,
        IDeadlineRule? deadline = null,
        string title = "Task title"
        )
    {
        TaskTemplate template = new(Id: id, Title: title, Dependencies: dependencies ?? [], Conditions: conditions ?? [], Deadline: deadline, Sources: ["https://..."], LastVerified: new DateOnly(2026, 12, 26));
        return template;
    }
}