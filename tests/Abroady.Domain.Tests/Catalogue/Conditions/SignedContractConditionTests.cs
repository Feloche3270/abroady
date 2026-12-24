using Abroady.Domain.Catalogue.Conditions;
using Abroady.Domain.Profiles;
using Abroady.Domain.Tests.Fakes;

namespace Abroady.Domain.Tests.Catalogue.Conditions;

public class SignedContractConditionTests
{
    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    public void IsMetBy_ProfileSignedContract_MatchesRequirement(bool requiresSignedContract, bool profileHasSignedContract, bool expected)
    {
        RelocationProfile profile = TestProfiles.CreateProfile(hasSignedContract: profileHasSignedContract);
        SignedContractCondition condition = new(requiresSignedContract);

        var actual = condition.IsMetBy(profile);

        Assert.Equal(expected, actual);
    }
}