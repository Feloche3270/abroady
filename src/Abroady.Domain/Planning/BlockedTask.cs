namespace Abroady.Domain.Planning;

public record BlockedTask(PlanTask PlanTask, IReadOnlyList<string> BlockingDependencies);
