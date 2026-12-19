namespace Abroady.Domain.Planning;

public record PlanTask(
    string Id,
    string Title,
    IReadOnlyList<string> Dependencies,
    DateOnly? DueDate,
    PlanTaskStatus Status);

