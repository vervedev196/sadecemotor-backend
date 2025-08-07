using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Communities.UploadImage;

public class UploadCommunityImageRequest(IFormFile file) : IRequest<Response<UploadCommunityImageResponse>>
{
    public IFormFile File { get; } = file;
}