using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Posts.Upload;

public class UploadImageRequest(Guid accountId, IFormFile file, string createdBy)
    : IRequest<Response<UploadImageResponse>>
{
    public Guid AccountId { get; } = accountId;
    public string CreatedBy { get; } = createdBy;
    public IFormFile File { get; } = file;
}