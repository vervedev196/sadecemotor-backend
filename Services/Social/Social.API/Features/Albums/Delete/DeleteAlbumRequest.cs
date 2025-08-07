using MediatR;

namespace Social.API.Features.Albums.Delete;

public class DeleteAlbumRequest(Guid accountId, Guid albumId) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid AlbumId { get; } = albumId;
}