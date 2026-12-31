namespace Abroady.Domain.Catalogue;

public class InvalidCatalogueException : Exception
{
    public InvalidCatalogueException(string message) : base(message)
    {
    }

    public InvalidCatalogueException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
