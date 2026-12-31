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

    public static IReadOnlyDictionary<string, IReadOnlyList<TaskTemplate>> LoadAll(string directory)
    {
        var catalogues = new Dictionary<string, IReadOnlyList<TaskTemplate>>();
        var paths = Directory.GetFiles(directory, "*.json");

        if (paths.Length == 0)
        {
            throw new InvalidCatalogueException($"No catalogue file found in '{directory}'.");
        }

        foreach (string path in paths)
        {
            IReadOnlyList<TaskTemplate> tasks = Load(Path.GetFileName(path), File.ReadAllText(path));
            string countryCode = Path.GetFileNameWithoutExtension(path).ToUpperInvariant();

            catalogues.Add(countryCode, tasks);
        }

        return catalogues;


    }
}

