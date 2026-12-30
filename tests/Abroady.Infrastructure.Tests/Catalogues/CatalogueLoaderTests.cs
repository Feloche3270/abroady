using System;
using System.Collections.Generic;
using System.Text;

using Abroady.Domain.Catalogue;
using Abroady.Infrastructure.Catalogues;

namespace Abroady.Infrastructure.Tests.Catalogues;

public class CatalogueLoaderTests
{
    [Fact]
    public void Load_ValidCatalogue_ReturnsTemplates()
    {
        string json = """[{"id": "housing", "title": "Find housing", "dependencies": ["eu-residence-document"], "conditions": [],"deadline": null,"sources": ["https://..."],"lastVerified": "2026-12-23"}, {"id": "eu-residence-document","title": "Get your EU residence document","dependencies": [],"conditions": [],"deadline": null,"sources": ["https://..."],"lastVerified": "2026-12-23"}]""";
        var tasks = CatalogueLoader.Load("dk.json", json);

        Assert.Equal("housing", tasks[1].Id);
        Assert.Equal("eu-residence-document", tasks[0].Id);
    }

    [Fact]
    public void Load_UnknownDependency_ThrowsWithFileName()
    {
        string json = """[{"id": "housing", "title": "Find housing", "dependencies": ["cpr-number"], "conditions": [],"deadline": null,"sources": ["https://..."],"lastVerified": "2026-12-23"}, {"id": "eu-residence-document","title": "Get your EU residence document","dependencies": [],"conditions": [],"deadline": null,"sources": ["https://..."],"lastVerified": "2026-12-23"}]""";

        var exception = Assert.Throws<InvalidCatalogueException>(() => CatalogueLoader.Load("dk.json", json));

        Assert.Contains("cpr-number", exception.Message);
        Assert.Contains("dk.json", exception.Message);
    }

    [Fact]
    public void Load_InvalidTask_ThrowsWithFileName()
    {
        string json = """[{"id": "housing", "dependencies": [], "conditions": [],"deadline": null,"sources": ["https://..."],"lastVerified": "2026-12-23"}, {"id": "eu-residence-document","title": "Get your EU residence document","dependencies": [],"conditions": [],"deadline": null,"sources": ["https://..."],"lastVerified": "2026-12-23"}]""";

        var exception = Assert.Throws<InvalidCatalogueException>(() => CatalogueLoader.Load("dk.json", json));

        Assert.Contains("title", exception.Message);
        Assert.Contains("dk.json", exception.Message);
    }

    [Fact]
    public void LoadAll_RealCatalogues_LoadsDenmark()
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "catalogues");
        var catalogues = CatalogueLoader.LoadAll(directory);

        Assert.Contains("DK", catalogues.Keys);
        Assert.NotEmpty(catalogues["DK"]);
    }

    [Fact]
    public void LoadAll_EmptyFolder_Throws()
    {
        var directory = Directory.CreateTempSubdirectory().FullName;

        var exception = Assert.Throws<InvalidCatalogueException>(() => CatalogueLoader.LoadAll(directory));

        Assert.Contains("No catalogue file found", exception.Message);
    }
}