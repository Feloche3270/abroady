using System;
using System.Text.Json;

using Abroady.Domain.Catalogue;
using Abroady.Domain.Profiles;

namespace Abroady.Infrastructure.Catalogues;

public static class CatalogueReader
{
    public static IReadOnlyList<TaskDto> Read(string json)
    {
        try
        {
            IReadOnlyList<TaskDto>? tasks = JsonSerializer.Deserialize<IReadOnlyList<TaskDto>>(json, JsonSerializerOptions.Web);

            if (tasks is null || tasks.Count == 0)
            {
                throw new InvalidCatalogueException("The catalogue is empty: a list of tasks is expected.");
            }

            return tasks;
        }
        catch (JsonException err)
        {
            throw new InvalidCatalogueException($"Invalid JSON: {err.Message}", err);
        }
    }
}
