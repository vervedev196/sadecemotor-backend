using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.Upload;

public class UploadEventImageRequest(Guid accountId, IFormFile file) : IRequest<Response<UploadEventImageResponse>>
{
    public Guid AccountId { get; } = accountId;
    public IFormFile File { get; } = file;
}