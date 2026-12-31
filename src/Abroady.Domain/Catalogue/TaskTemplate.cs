using Abroady.Domain.Catalogue.Conditions;
using Abroady.Domain.Catalogue.Deadlines;

namespace Abroady.Domain.Catalogue;

public record TaskTemplate(
    string Id,
    string Title,
    IReadOnlyList<string> Dependencies,
    IReadOnlyList<ICondition> Conditions,
    IReadOnlyList<string> Sources,
    DateOnly LastVerified,
    IDeadlineRule? Deadline = null
    );