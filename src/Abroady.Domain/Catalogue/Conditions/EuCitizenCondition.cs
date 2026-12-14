using Abroady.Domain.Profiles;

namespace Abroady.Domain.Catalogue.Conditions;


public record EuCitizenCondition(bool RequiresEuCitizen) : ICondition
{
    public bool IsMetBy(RelocationProfile profile)
    {
        return profile.IsEuCitizen == RequiresEuCitizen;
    }
}
