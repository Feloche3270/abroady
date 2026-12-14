using Abroady.Domain.Catalogue.Conditions;
using Abroady.Domain.Profiles;

namespace Abroady.Domain.Tests.Fakes;


public record FakeCondition(bool IsMet) : ICondition
{
    public bool IsMetBy(RelocationProfile profile)
    {
        return IsMet;
    }
}
