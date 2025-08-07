using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.BusinessAccounts.Get;

public class GetBusinessAccountRequest(Guid accountId) : IRequest<Response<GetBusinessAccountResponse>>
{
    public Guid AccountId { get; } = accountId;
}