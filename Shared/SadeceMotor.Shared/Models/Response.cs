namespace SadeceMotor.Shared.Models;

public class Response<TResponse>
{
    public Response()
    {
    }

    public Response(TResponse data)
    {
        Success = true;
        Errors = null;
        Data = data;
    }

    public Response(bool success, List<string>? errors) : this()
    {
        Success = success;
        Errors = errors;
    }

    public bool Success { get; set; }
    public List<string>? Errors { get; set; }
    public TResponse? Data { get; set; }
}