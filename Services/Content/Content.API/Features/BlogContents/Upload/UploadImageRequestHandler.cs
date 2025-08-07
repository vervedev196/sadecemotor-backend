using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.Upload;

public class UploadImageRequestHandler(IStorage storage) : IRequestHandler<UploadImageRequest, Response<UploadImageResponse>>
{
    public async Task<Response<UploadImageResponse>> Handle(UploadImageRequest request, CancellationToken cancellationToken)
    {
        var url = await storage.UploadFileAsync("content-service/blog/content", $"{Guid.NewGuid().ToString()}-{DateTime.UtcNow.Ticks}", request.File);
        
        var result = new UploadImageResponse(url.ToAbsoluteUrl());
        var response = new Response<UploadImageResponse>(result);
        return response;
    }
}