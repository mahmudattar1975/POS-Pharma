namespace PharmaApp.Hardware;

// An expected hardware/configuration failure with the HTTP status the controller should return.
// Anything else escaping the hardware layer is an unexpected fault and becomes a generic 500.
public sealed class HardwareException : Exception
{
    public int StatusCode { get; }

    public HardwareException(int statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}
