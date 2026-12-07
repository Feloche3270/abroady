namespace Abroady.Domain.Catalogue;

public record TaskTemplate(string Id, string Title, IReadOnlyList<string> Dependencies);