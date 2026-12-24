using Abroady.Domain.Catalogue.Conditions;
using Abroady.Domain.Profiles;
using Abroady.Domain.Tests.Fakes;

namespace Abroady.Domain.Tests.Catalogue.Conditions;

public class HousingConditionTests
{
    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    public void IsMetBy_ProfileHousing_MatchesRequirement(bool requiresHousing, bool profileHasHousing, bool expected)
    {
        RelocationProfile profile = TestProfiles.CreateProfile(hasHousing: profileHasHousing);
        HousingCondition condition = new(requiresHousing);

        var actual = condition.IsMetBy(profile);

        Assert.Equal(expected, actual);
    }
}