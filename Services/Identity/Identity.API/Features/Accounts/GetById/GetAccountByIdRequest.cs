using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.GetById;

public class GetAccountByIdRequest(Guid accountId) : IRequest<Response<GetAccountByIdResponse>>
{
    public Guid AccountId { get; } = accountId;
}