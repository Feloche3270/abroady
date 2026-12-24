using Abroady.Domain.Profiles;

namespace Abroady.Domain.Catalogue.Conditions;

public record SignedContractCondition(bool RequiresSignedContract) : ICondition
{
    public bool IsMetBy(RelocationProfile profile)
    {
        return profile.HasSignedContract == RequiresSignedContract;
    }
}