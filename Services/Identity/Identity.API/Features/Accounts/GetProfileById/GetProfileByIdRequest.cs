using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.GetProfileById;

public class GetProfileByIdRequest(Guid accountId, Guid? classifieddId = null) : IRequest<Response<GetProfileByIdResponse>>
{
    public Guid AccountId { get; } = accountId;
    public Guid? ClassifiedAdId { get; } = classifieddId;
}