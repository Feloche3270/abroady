using Abroady.Domain.Catalogue;
using Abroady.Domain.Catalogue.Deadlines;

namespace Abroady.Domain.Tests.Catalogue;

public class TaskTemplateTests
{
    [Fact]
    public void Deadline_NotGiven_IsNull()
    {
        TaskTemplate a = new("a", "Task A", [], [], [], new DateOnly(2026, 12, 26));

        Assert.Null(a.Deadline);
    }

    [Fact]
    public void Deadline_Given_ReturnsRule()
    {
        TaskTemplate a = new("a", "Task A", [], [], [], new DateOnly(2027, 1, 10), new FixedDateDeadline(new DateOnly(2027, 1, 10)));

        Assert.Equal(new FixedDateDeadline(new DateOnly(2027, 1, 10)), a.Deadline);
    }
}