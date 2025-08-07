namespace SadeceMotor.Shared.Interfaces;

public interface IExternalCommunicationLogger<T> : IExternalCommunicationLogger
{
    
}


public interface IExternalCommunicationLogger
{
    Task Log(HttpRequestMessage request, HttpResponseMessage response, int durationMs, Exception exception);
    
}