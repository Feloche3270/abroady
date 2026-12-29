using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

using Abroady.Domain.Catalogue;
using Abroady.Domain.Catalogue.Conditions;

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
        List<ICondition> conditions = [];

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
        else
        {
            foreach (var condition in dto.Conditions)
            {
                var result = ToCondition(condition, mistakes, dto.Id);
                if (result is not null)
                {
                    conditions.Add(result);
                }
            }
        }

        if (dto.Sources is null || dto.Sources.Count == 0)
        {
            mistakes.Add($"Task '{dto.Id}': 'sources' is missing.");
        }

        if (!isDateValid)
        {
            mistakes.Add($"Task '{dto.Id}': 'lastVerified' is missing or isn't a date (yyyy-MM-dd).");
        }

        if (dto.Id is null || dto.Title is null || dto.Dependencies is null || dto.Conditions is null || dto.Sources is null || dto.Sources.Count == 0 || !isDateValid)
        {
            return null;
        }

        return new TaskTemplate(dto.Id, dto.Title, dto.Dependencies, conditions, dto.Sources, lastVerified);
    }

    private static ICondition? ToCondition(ConditionDto dto, List<string> mistakes, string? taskId)
    {
        if (dto.Requires is null)
        {
            mistakes.Add($"Task '{taskId}': condition '{dto.Type}' 'requires' is missing.");
            return null;
        }

        ICondition? condition = dto.Type switch
        {
            "euCitizen" => new EuCitizenCondition(dto.Requires.Value),
            "housing" => new HousingCondition(dto.Requires.Value),
            "signedContract" => new SignedContractCondition(dto.Requires.Value),
            _ => null,
        };

        if (condition is null)
        {
            mistakes.Add($"Task '{taskId}': unknown condition '{dto.Type}'.");
        }

        return condition;
    }

}
