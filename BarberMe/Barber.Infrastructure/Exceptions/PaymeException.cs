namespace Barber.Infrastructure.Exceptions;

// Custom exception class
public class PaymeException : Exception
{
    public int Code { get; }
    public object? Data { get; }

    public PaymeException(int code, string message, object? data = null) : base(message)
    {
        Code = code;
        Data = data;
    }
}