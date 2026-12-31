using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

using Abroady.Domain.Catalogue;
using Abroady.Infrastructure.Catalogues;

namespace Abroady.Infrastructure.Tests.Catalogues;

public class CatalogueReaderTests
{
    [Fact]
    public void Read_ValidTask_ReturnsAllFields()
    {
        string json = """
            [{"id": "tax-card","title": "Get your tax card","dependencies": [],"conditions": [{"type": "signedContract","requires": true}],"deadline": {"type": "fromJobStart","days": -14},"sources": ["https://..."],"lastVerified": "2026-12-23"}]
            """;

        var tasks = CatalogueReader.Read(json);
        var task = Assert.Single(tasks);

        Assert.Equal("tax-card", task.Id);
        Assert.Equal("Get your tax card", task.Title);
        Assert.Equal([], task.Dependencies);
        Assert.Equal([new ConditionDto("signedContract", true)], task.Conditions);
        Assert.Equal(JsonValueKind.Object, task.Deadline.ValueKind);
        Assert.Equal(["https://..."], task.Sources);
        Assert.Equal("2026-12-23", task.LastVerified);
    }

    [Fact]
    public void Read_DeadlineNull_IsNull()
    {
        string json = """
        [{ "id": "tax-card", "title": "Get your tax card", "deadline": null }]
        """;

        var tasks = CatalogueReader.Read(json);

        var task = Assert.Single(tasks);
        Assert.Equal(JsonValueKind.Null, task.Deadline.ValueKind);

    }

    [Fact]
    public void Read_DeadlineMissing_IsUndefined()
    {
        string json = """
        [{ "id": "tax-card", "title": "Get your tax card" }]
        """;

        var tasks = CatalogueReader.Read(json);

        var task = Assert.Single(tasks);
        Assert.Equal(JsonValueKind.Undefined, task.Deadline.ValueKind);
    }

    [Fact]
    public void Read_InvalidJson_Throws()
    {
        string json = "[{";

        var exception = Assert.Throws<InvalidCatalogueException>(() => CatalogueReader.Read(json));

        Assert.Contains("Invalid JSON", exception.Message);

    }
}