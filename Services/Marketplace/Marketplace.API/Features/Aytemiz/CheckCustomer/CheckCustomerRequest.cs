using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.Aytemiz.CheckCustomer;

public class CheckCustomerRequest : IRequest<Response<CheckCustomerResponse>>
{
    public Guid AccountId { get; set; }

    public CheckCustomerRequest()
    {
        
    }

    public CheckCustomerRequest(Guid accountId)
    {
        AccountId = accountId;
    }
}