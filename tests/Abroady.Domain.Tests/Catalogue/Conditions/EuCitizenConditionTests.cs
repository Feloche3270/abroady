using Abroady.Domain.Catalogue.Conditions;
using Abroady.Domain.Profiles;
using Abroady.Domain.Tests.Fakes;

namespace Abroady.Domain.Tests.Catalogue.Conditions;

public class EuCitizenConditionTests
{
    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    public void IsMetBy_ProfileCitizenship_MatchesRequirement(bool requiresEu, bool profileIsEu, bool expected)
    {
        RelocationProfile profile = TestProfiles.CreateProfile(profileIsEu);
        EuCitizenCondition condition = new(requiresEu);

        var actual = condition.IsMetBy(profile);

        Assert.Equal(expected, actual);
    }
}