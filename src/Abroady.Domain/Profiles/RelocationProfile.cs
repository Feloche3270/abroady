namespace Abroady.Domain.Profiles;

public record RelocationProfile(
    string CountryCode, //international standard ISO 3166-1 alpha-2
    string City, 
    DateOnly ArrivalDate, 
    bool IsEuCitizen, 
    bool HasSignedContract, 
    bool HasHousing, 
    DateOnly? JobStartDate = null
    );