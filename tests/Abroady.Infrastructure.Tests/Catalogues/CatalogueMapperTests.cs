using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

using Abroady.Domain.Catalogue;
using Abroady.Infrastructure.Catalogues;

namespace Abroady.Infrastructure.Tests.Catalogues;

public class CatalogueMapperTests
{
    [Fact]
    public void Map_ValidTasks_ReturnsTemplates()
    {
        TaskDto dto = new TaskDto(Id: "mitid", Title: "Get your mitid", Dependencies: [], Conditions: [], Deadline: JsonSerializer.SerializeToElement<object?>(null), Sources: ["https://..."], LastVerified: "2026-12-29");
        List<TaskDto> dtos = [dto];

        var tasks = CatalogueMapper.Map(dtos);
        var task = Assert.Single(tasks);

        Assert.Equal("mitid", task.Id);
        Assert.Equal("Get your mitid", task.Title);
        Assert.Equal(["https://..."], task.Sources);
        Assert.Equal(new DateOnly(2026, 12, 29), task.LastVerified);
        Assert.Null(task.Deadline);
    }
}