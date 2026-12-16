using Abroady.Domain.Catalogue.Deadlines;
using Abroady.Domain.Profiles;
using Abroady.Domain.Tests.Fakes;

namespace Abroady.Domain.Tests.Catalogue.Deadlines;

public class FixedDateDeadlineTests
{
    [Fact]
    public void DueDateFor_AnyProfile_ReturnsFixedDate()
    {
        DateOnly fixedDate = DateOnly.ParseExact("2027-01-10", "yyyy-MM-dd");
        RelocationProfile profileWithJobStartDate = TestProfiles.CreateProfile(jobStartDate: new DateOnly(2027, 4, 24));
        RelocationProfile profileNoJobStartDate = TestProfiles.CreateProfile(arrivalDate: new DateOnly(2026, 12, 28), jobStartDate: null);
        FixedDateDeadline deadline = new(fixedDate);

        var actualNoJobStartDate = deadline.DueDateFor(profileNoJobStartDate);
        var actualWithJobStartDate = deadline.DueDateFor(profileWithJobStartDate);

        Assert.Equal(new DateOnly(2027, 1, 10), actualNoJobStartDate);
        Assert.Equal(new DateOnly(2027, 1, 10), actualWithJobStartDate);
    }
}