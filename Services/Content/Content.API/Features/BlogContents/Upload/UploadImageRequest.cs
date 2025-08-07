using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.Upload;

public class UploadImageRequest(IFormFile file, string createdBy)
    : IRequest<Response<UploadImageResponse>>
{
    public IFormFile File { get; } = file;
    [JsonIgnore] public string CreatedBy { get; } = createdBy;
}