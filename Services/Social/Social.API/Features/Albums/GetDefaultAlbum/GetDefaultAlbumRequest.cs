using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Albums.GetDefaultAlbum;

public class GetDefaultAlbumRequest(Guid accountId) : IRequest<Response<GetDefaultAlbumResponse>>
{
    public Guid AccountId { get; } = accountId;
}