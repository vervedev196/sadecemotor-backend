using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.UploadFile;

public class UploadFileRequest(IFormFile file) : IRequest<Response<UploadFileResponse>>
{
    public IFormFile File { get; } = file;
}