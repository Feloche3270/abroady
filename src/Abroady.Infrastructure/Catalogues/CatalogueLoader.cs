using Abroady.Domain.Catalogue;

namespace Abroady.Infrastructure.Catalogues;

public static class CatalogueLoader
{
    public static IReadOnlyList<TaskTemplate> Load(string fileName, string json)
    {
        try
        {
            var tasksDto = CatalogueReader.Read(json);
            var tasksTemplate = CatalogueMapper.Map(tasksDto);
            return TaskOrdering.Order(tasksTemplate);
        }
        catch (InvalidCatalogueException err)
        {
            throw new InvalidCatalogueException($"Error in {fileName}: {err.Message}", err);
        }
    }
}

