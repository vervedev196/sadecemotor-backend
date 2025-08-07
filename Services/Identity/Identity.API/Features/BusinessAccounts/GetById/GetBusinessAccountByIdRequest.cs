using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.BusinessAccounts.GetById;

public class GetBusinessAccountByIdRequest(Guid accountId) : IRequest<Response<GetBusinessAccountByIdResponse>>
{
    public Guid AccountId { get; } = accountId;
}