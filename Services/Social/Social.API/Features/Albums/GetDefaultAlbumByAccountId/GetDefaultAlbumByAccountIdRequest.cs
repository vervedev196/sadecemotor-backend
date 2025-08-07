using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Albums.GetDefaultAlbumByAccountId;

public class GetDefaultAlbumByAccountIdRequest(Guid accountId) : IRequest<Response<GetDefaultAlbumByAccountIdResponse>>
{
    public Guid AccountId { get; } = accountId;
}