using Abroady.Domain.Catalogue.Conditions;
using Abroady.Domain.Profiles;

namespace Abroady.Domain.Tests.Catalogue.Conditions;

public class EuCitizenConditionTests
{
    private static RelocationProfile CreateProfile(bool isEuCitizen)
    {
        RelocationProfile profile = new(CountryCode: "DK", City: "Copenhagen", ArrivalDate: new DateOnly(2026, 12, 14), IsEuCitizen: isEuCitizen, HasSignedContract: true, HasHousing: true);
        return profile;
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    public void IsMetBy_ProfileCitizenship_MatchesRequirement(bool requiresEu, bool profileIsEu, bool expected)
    {
        RelocationProfile profile = CreateProfile(profileIsEu);
        EuCitizenCondition condition = new(requiresEu);

        var actual = condition.IsMetBy(profile);

        Assert.Equal(expected, actual);
    }
}