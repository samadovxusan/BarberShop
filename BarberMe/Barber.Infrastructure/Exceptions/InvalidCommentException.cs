namespace Barber.Infrastructure.Exceptions;

public class InvalidCommentException : Exception
{
    public InvalidCommentException(string message) : base(message)
    {
    }
}