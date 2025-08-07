using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Albums.Upload;

public class UploadAlbumImageRequest(Guid accountId, Guid albumId, IFormFile file) : IRequest<Response<UploadAlbumImageResponse>>
{
    public Guid AccountId { get; } = accountId;
    public Guid AlbumId { get; } = albumId;
    public IFormFile File { get; } = file;
}