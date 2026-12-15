using System.Text.Json.Serialization;

using Abroady.Domain.Profiles;

namespace Abroady.Domain.Catalogue.Conditions;

public interface ICondition
{
    public bool IsMetBy(RelocationProfile profile);

}

