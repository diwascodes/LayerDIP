namespace LayeredDIP.Domain.Exceptions;

// Thrown when a business rule is violated in the Service layer
// Web layer maps this to HTTP 400 Bad Request
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
}
