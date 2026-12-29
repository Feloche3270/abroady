using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

using Abroady.Domain.Catalogue;
using Abroady.Domain.Catalogue.Conditions;
using Abroady.Domain.Catalogue.Deadlines;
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

    [Fact]
    public void Map_KnownConditions_CreatesConditions()
    {
        TaskDto dto = new TaskDto(Id: "mitid", Title: "Get your mitid", Dependencies: [], Conditions: [new ConditionDto("euCitizen", true), new ConditionDto("housing", false), new ConditionDto("signedContract", true)], Deadline: JsonSerializer.SerializeToElement<object?>(null), Sources: ["https://..."], LastVerified: "2026-12-29");
        List<TaskDto> dtos = [dto];

        var tasks = CatalogueMapper.Map(dtos);
        var task = Assert.Single(tasks);

        IReadOnlyList<ICondition> expected =
        [
            new EuCitizenCondition(true),
            new HousingCondition(false),
            new SignedContractCondition(true)
        ];

        Assert.Equal(expected, task.Conditions);
    }

    [Fact]
    public void Map_FixedDate_CreatesDeadlineRules()
    {
        TaskDto dto = CreateDto(conditions: [], deadlineJson: """{"type": "fixedDate", "date": "2027-01-10"}""");

        List<TaskDto> dtos = [dto];

        var tasks = CatalogueMapper.Map(dtos);
        var task = Assert.Single(tasks);

        Assert.Equal(new FixedDateDeadline(new DateOnly(2027, 01, 10)), task.Deadline);
    }

    [Fact]
    public void Map_FromJobStart_CreatesArrivalDeadline()
    {
        var dto = CreateDto(conditions: [], deadlineJson: """{ "type": "fromJobStart", "days": -14 }""");

        List<TaskDto> dtos = [dto];

        var tasks = CatalogueMapper.Map(dtos);
        var task = Assert.Single(tasks);

        Assert.Equal(new JobStartDeadline(-14), task.Deadline);
    }

    [Fact]
    public void Map_FromArrivalDeadline_CreatesArrivalDeadline()
    {
        var dto = CreateDto(conditions: [], deadlineJson: """{ "type": "fromArrival", "days": 15 }""");

        List<TaskDto> dtos = [dto];

        var tasks = CatalogueMapper.Map(dtos);
        var task = Assert.Single(tasks);

        Assert.Equal(new ArrivalDeadline(15), task.Deadline);
    }

    private static TaskDto CreateDto(IReadOnlyList<ConditionDto>? conditions = null, string deadlineJson = "null")
    {
        return new TaskDto("id-helper", "title helper", [], conditions, JsonSerializer.Deserialize<JsonElement>(deadlineJson), ["https://..."], "2026-12-29");
    }
}