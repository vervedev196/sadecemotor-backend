using MediatR;

namespace Social.API.Features.Albums.MarkAsDefault;

public class MarkAlbumAsDefaultRequest(Guid accountId, Guid albumId) : IRequest
{
    public Guid AccountId { get; } = accountId;
    public Guid AlbumId { get; } = albumId;
}