using System;
using System.Collections.Generic;
using System.Diagnostics;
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

    [Fact]
    public void Map_UnknownConditionType_Throws()
    {
        var dto = CreateDto(conditions: [new ConditionDto("hosing", true)], deadlineJson: """{ "type": "fromArrival", "days": 15 }""");

        List<TaskDto> dtos = [dto];

        var exception = Assert.Throws<InvalidCatalogueException>(() => CatalogueMapper.Map(dtos));

        Assert.Contains("hosing", exception.Message);
    }

    [Fact]
    public void Map_UnknownDeadlineType_Throws()
    {
        var dto = CreateDto(conditions: [], deadlineJson: """{ "type": "fromArival", "days": 15 }""");

        List<TaskDto> dtos = [dto];

        var exception = Assert.Throws<InvalidCatalogueException>(() => CatalogueMapper.Map(dtos));

        Assert.Contains("fromArival", exception.Message);
    }

    [Fact]
    public void Map_InvalidFixedDate_Throws()
    {
        var dto = CreateDto(conditions: [], deadlineJson: """{ "type": "fixedDate", "date": "2027-13-45" }""");

        List<TaskDto> dtos = [dto];


        var exception = Assert.Throws<InvalidCatalogueException>(() => CatalogueMapper.Map(dtos));

        Assert.Contains("fixedDate", exception.Message);
    }

    [Fact]
    public void Map_MissingDeadline_Throws()
    {
        var dto = CreateDto(conditions: []) with { Deadline = default };

        List<TaskDto> dtos = [dto];

        var exception = Assert.Throws<InvalidCatalogueException>(() => CatalogueMapper.Map(dtos));

        Assert.Contains("deadline", exception.Message);
    }

    [Fact]
    public void Map_NoSource_Throws()
    {
        var dto = CreateDto(conditions: []) with { Sources = [] };

        List<TaskDto> dtos = [dto];

        var exception = Assert.Throws<InvalidCatalogueException>(() => CatalogueMapper.Map(dtos));

        Assert.Contains("sources", exception.Message);
    }

    [Fact]
    public void Map_TwoMistakesInOneTask_ReportsBoth()
    {
        var dto = CreateDto(conditions: [new ConditionDto("hosing", true)]) with { Title = null };

        List<TaskDto> dtos = [dto];

        var exception = Assert.Throws<InvalidCatalogueException>(() => CatalogueMapper.Map(dtos));

        Assert.Contains("title", exception.Message);
        Assert.Contains("hosing", exception.Message);
    }

    private static TaskDto CreateDto(string id = "id-helper", string title = "title helper", IReadOnlyList<ConditionDto>? conditions = null, string deadlineJson = "null")
    {
        return new TaskDto(Id: id, Title: title, [], conditions, JsonSerializer.Deserialize<JsonElement>(deadlineJson), Sources: ["https://..."], "2026-12-29");
    }
}