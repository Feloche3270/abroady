namespace Abroady.Domain.Catalogue;

public class InvalidCatalogueException : Exception
{
    public InvalidCatalogueException(string message) : base(message)
    {
        message = base.Message;
    }
}
