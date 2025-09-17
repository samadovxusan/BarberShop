namespace Barber.Infrastructure.Exceptions;

public class ImageValidationException : Exception
{
    public ImageValidationException(string message) : base(message)
    {
    }
}