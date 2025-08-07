using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Friendships.GetProfileById;

public class GetProfileByIdRequest(Guid accountId, Guid profileId) : IRequest<Response<GetProfileByIdResponse>>
{
    public Guid AccountId { get; } = accountId;
    public Guid ProfileId { get; } = profileId;
}