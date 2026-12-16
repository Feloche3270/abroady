using Abroady.Domain.Profiles;

namespace Abroady.Domain.Catalogue.Deadlines;

public interface IDeadlineRule
{
    public DateOnly? DueDateFor(RelocationProfile profile);

}
