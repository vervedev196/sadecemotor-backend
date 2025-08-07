using AutoMapper;
using MediatR;
using Payments.API.Constants;
using Payments.API.Exceptions;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using SadeceMotor.Shared.Services.MsuPayment;
using SadeceMotor.Shared.Services.MsuPayment.RequestModels;

namespace Payments.API.Features.Aytemiz.QueryCard;

public class AytemizQueryCardRequestHandler(IMsuPaymentService msuPaymentService, IMapper mapper) : IRequestHandler<AytemizQueryCardRequest, Response<AytemizQueryCardResponse>>
{
    public async Task<Response<AytemizQueryCardResponse>> Handle(AytemizQueryCardRequest request, CancellationToken cancellationToken)
    {

        var attributes = await IdentityGrpcClient.GetAccountAttributes(request.UserId, cancellationToken);
        var customerId = attributes.Attributes.FirstOrDefault(a => a.Key == "CustomerId")?.Value;
        if (string.IsNullOrEmpty(customerId))
        {
            throw new AytemizAccountNotFoundException(ErrorMessages.AytemizAccountNotFound);
        }

        var result = await msuPaymentService.QueryCard(new QueryCardRequest(customerId));
            
        return mapper.Map<Response<AytemizQueryCardResponse>>(result);
    }
}