using System.Text.Json;

namespace Abroady.Infrastructure.Catalogues;

public record TaskDto(
    string? Id,
    string? Title,
    IReadOnlyList<string>? Dependencies,
    IReadOnlyList<ConditionDto>? Conditions,
    JsonElement Deadline,
    IReadOnlyList<string>? Sources,
    string? LastVerified
    );
