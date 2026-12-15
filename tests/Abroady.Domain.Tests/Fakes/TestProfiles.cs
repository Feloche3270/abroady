using Abroady.Domain.Profiles;

namespace Abroady.Domain.Tests.Fakes;

public class TestProfiles
{
    public static RelocationProfile CreateProfile(bool isEuCitizen = true)
    {
        RelocationProfile profile = new(CountryCode: "DK", City: "Copenhagen", ArrivalDate: new DateOnly(2026, 12, 14), IsEuCitizen: isEuCitizen, HasSignedContract: true, HasHousing: true);
        return profile;
    }
}