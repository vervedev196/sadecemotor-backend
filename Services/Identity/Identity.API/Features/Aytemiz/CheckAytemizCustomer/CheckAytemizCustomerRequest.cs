using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Aytemiz.CheckAytemizCustomer;

public class CheckAytemizCustomerRequest(Guid accountId) : IRequest<Response<CheckAytemizCustomerResponse>>
{
    public Guid AccountId { get; } = accountId;
}