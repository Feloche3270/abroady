using Abroady.Domain.Profiles;

namespace Abroady.Domain.Catalogue.Conditions;

public record HousingCondition(bool RequiresHousing) : ICondition
{
    public bool IsMetBy(RelocationProfile profile)
    {
        return profile.HasHousing == RequiresHousing;
    }
}
