using System;
using System.Collections.Generic;
using System.Text;

using Abroady.Domain.Profiles;

namespace Abroady.Domain.Catalogue.Deadlines;

public record FixedDateDeadline(DateOnly DueDate) : IDeadlineRule
{
    public DateOnly? DueDateFor(RelocationProfile profile)
    {
        return DueDate;
    }
}