using Abroady.Domain.Catalogue.Deadlines;
using Abroady.Domain.Profiles;
using Abroady.Domain.Tests.Fakes;

namespace Abroady.Domain.Tests.Catalogue.Deadlines;

public class ArrivalDeadlineTests
{
    [Theory]
    [InlineData(-30, "2027-01-10", "2026-12-11")]
    [InlineData(0, "2026-12-14", "2026-12-14")]
    [InlineData(5, "2026-12-14", "2026-12-19")]
    public void DueDateFor_DaysFromArrival_ReturnsArrivalPlusDays(int days, string profileArrivalDate, string expectedString)
    {
        DateOnly arrivalDate = DateOnly.ParseExact(profileArrivalDate, "yyyy-MM-dd");
        DateOnly expected = DateOnly.ParseExact(expectedString, "yyyy-MM-dd");
        RelocationProfile profile = TestProfiles.CreateProfile(arrivalDate: arrivalDate);
        ArrivalDeadline deadline = new(days);

        var actual = deadline.DueDateFor(profile);
        
        Assert.Equal(expected, actual);
    }

}
