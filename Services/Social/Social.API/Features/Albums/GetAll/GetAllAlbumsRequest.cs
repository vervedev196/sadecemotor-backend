using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Albums.GetAll;

public class GetAllAlbumsRequest(Guid accountId) : IRequest<Response<List<GetAllAlbumsResponse>>>
{
    public Guid AccountId { get; } = accountId;
}