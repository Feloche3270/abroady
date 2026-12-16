using Abroady.Domain.Catalogue.Deadlines;
using Abroady.Domain.Profiles;
using Abroady.Domain.Tests.Fakes;

namespace Abroady.Domain.Tests.Catalogue.Deadlines;

public class JobStartDeadlineTests
{
    [Theory]
    [InlineData(-60, "2027-01-10", "2026-11-11")]
    [InlineData(0, "2026-12-14", "2026-12-14")]
    [InlineData(5, "2026-12-14", "2026-12-19")]
    public void DueDateFor_DaysFromJobStart_ReturnsJobStartPlusDays(int days, string profileJobStartDate, string expectedString)
    {
        DateOnly jobStartDate = DateOnly.ParseExact(profileJobStartDate, "yyyy-MM-dd");
        DateOnly expected = DateOnly.ParseExact(expectedString, "yyyy-MM-dd");
        RelocationProfile profile = TestProfiles.CreateProfile(jobStartDate: jobStartDate);
        JobStartDeadline deadline = new(days);

        var actual = deadline.DueDateFor(profile);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void DueDateFor_NoJobStart_ReturnsNull()
    {
        RelocationProfile profile = TestProfiles.CreateProfile(jobStartDate: null);
        JobStartDeadline deadline = new(5);

        var actual = deadline.DueDateFor(profile);

        Assert.Null(actual);
    }
}