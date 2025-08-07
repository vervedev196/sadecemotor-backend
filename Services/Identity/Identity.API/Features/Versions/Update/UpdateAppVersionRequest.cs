using MediatR;

namespace Identity.API.Features.Versions.Update;

public class UpdateAppVersionRequest : IRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Android { get; set; }
    public string? Ios { get; set; }
}