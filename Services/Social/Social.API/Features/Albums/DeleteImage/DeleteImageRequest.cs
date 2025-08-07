using MediatR;

namespace Social.API.Features.Albums.DeleteImage;

public class DeleteAlbumImageRequest(Guid accountId, Guid albumId, Guid imageId) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid AlbumId { get; } = albumId;
    public Guid ImageId { get; } = imageId;
}