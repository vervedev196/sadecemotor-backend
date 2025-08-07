namespace SadeceMotor.Shared.Exceptions;

public class BaseException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; set; } = statusCode;
}