using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Albums.GetById;

public class GetAlbumByIdRequest(Guid accountId, Guid albumId) : IRequest<Response<GetAlbumByIdResponse>>
{
    public Guid AccountId { get; } = accountId;
    public Guid AlbumId { get; } = albumId;
}