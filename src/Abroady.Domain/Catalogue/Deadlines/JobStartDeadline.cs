using System;
using System.Collections.Generic;
using System.Text;

using Abroady.Domain.Profiles;

namespace Abroady.Domain.Catalogue.Deadlines;

public record JobStartDeadline(int DaysFromArrival) : IDeadlineRule
{
    public DateOnly? DueDateFor(RelocationProfile profile)
    {
        return profile.JobStartDate?.AddDays(DaysFromArrival);
    }
}

