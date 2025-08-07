using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Communities.GetById;

public class GetCommunityByIdRequest(Guid accountId, Guid communityId) : IRequest<Response<GetCommunityByIdResponse>>
{
    public Guid CommunityId { get; } = communityId;
    public Guid AccountId { get; } = accountId;
}