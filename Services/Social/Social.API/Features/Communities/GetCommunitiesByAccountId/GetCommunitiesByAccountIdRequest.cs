using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Communities.GetCommunitiesByAccountId;

public class GetCommunitiesByAccountIdRequest(Guid accountId, Guid requestedAccountId) : IRequest<Response<List<GetCommunitiesByAccountIdResponse>>>
{
    public Guid AccountId { get; } = accountId;
    public Guid RequestedAccountId { get; } = requestedAccountId;
}