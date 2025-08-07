using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.Unlock;

public class AccountUnlockRequest(Guid accountId) : LoggableRequest, IRequest
{
    public Guid AccountId { get; } = accountId;
}