using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

using Abroady.Domain.Catalogue;

namespace Abroady.Infrastructure.Catalogues;

public static class CatalogueMapper
{
    public static IReadOnlyList<TaskTemplate> Map(IReadOnlyList<TaskDto> dtos)
    {
        List<TaskTemplate> templates = [];
        List<string> mistakes = [];

        foreach (var dto in dtos)
        {
            var result = ToTemplate(dto, mistakes);
            if (result is not null)
            {
                templates.Add(result);
            }
        }

        if (mistakes.Count > 0)
        {
            throw new InvalidCatalogueException(string.Join(Environment.NewLine, mistakes));
        }

        return templates;
    }

    private static TaskTemplate? ToTemplate(TaskDto dto, List<string> mistakes)
    {
        var isDateValid = DateOnly.TryParseExact(dto.LastVerified, "yyyy-MM-dd", out var lastVerified);

        if (dto.Id is null)
        {
            mistakes.Add($"Task with title '{dto.Title}': 'id' is missing.");
        }

        if (dto.Title is null)
        {
            mistakes.Add($"Task '{dto.Id}': 'title' is missing.");
        }

        if (dto.Dependencies is null)
        {
            mistakes.Add($"Task '{dto.Id}': 'dependencies' is missing.");
        }

        if (dto.Conditions is null)
        {
            mistakes.Add($"Task '{dto.Id}': 'conditions' is missing.");
        }

        if (dto.Sources is null || dto.Sources.Count == 0)
        {
            mistakes.Add($"Task '{dto.Id}': 'sources' is missing.");
        }

        if (!isDateValid)
        {
            mistakes.Add($"'lastVerified' is missing or isn't a date (yyyy-MM-dd).");
        }

        if (dto.Id is null || dto.Title is null || dto.Dependencies is null || dto.Conditions is null || dto.Sources is null || dto.Sources.Count == 0 || !isDateValid)
        {
            return null;
        }

        return new TaskTemplate(dto.Id, dto.Title, dto.Dependencies, [], dto.Sources, lastVerified);
    }
}
