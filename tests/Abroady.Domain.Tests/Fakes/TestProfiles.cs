using Abroady.Domain.Profiles;

namespace Abroady.Domain.Tests.Fakes;

public static class TestProfiles
{
    public static RelocationProfile CreateProfile(bool isEuCitizen = true, DateOnly? arrivalDate = null, DateOnly? jobStartDate = null, bool hasSignedContract = true, bool hasHousing = true)
    {
        RelocationProfile profile = new(CountryCode: "DK", City: "Copenhagen", ArrivalDate: arrivalDate ?? new DateOnly(2026, 12, 14), IsEuCitizen: isEuCitizen, HasSignedContract: hasSignedContract, HasHousing: hasHousing, JobStartDate: jobStartDate);
        return profile;
    }
}