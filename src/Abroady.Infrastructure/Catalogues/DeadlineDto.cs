using System;
namespace Abroady.Infrastructure.Catalogues;

public record DeadlineDto(string? Type, int? Days, string? Date)
{
}
