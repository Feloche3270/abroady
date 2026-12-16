using Abroady.Domain.Profiles;

namespace Abroady.Domain.Tests.Fakes;

public class TestProfiles
{
    public static RelocationProfile CreateProfile(bool isEuCitizen = true, DateOnly? arrivalDate = null, DateOnly? jobStartDate = null)
    {
        RelocationProfile profile = new(CountryCode: "DK", City: "Copenhagen", ArrivalDate: arrivalDate ?? new DateOnly(2026, 12, 14), IsEuCitizen: isEuCitizen, HasSignedContract: true, HasHousing: true, JobStartDate: jobStartDate);
        return profile;
    }
}