using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using SadeceMotor.Shared.Services.Aytemiz;
using SadeceMotor.Shared.Services.Aytemiz.RequestModels;

namespace Payments.API.Features.Aytemiz.ListPaymentCode;

public class ListPaymentCodeRequestHandler(IAytemizCrmService aytemizCrmService, IMapper mapper) : IRequestHandler<ListPaymentCodeRequest,Response<ListPaymentCodeResponse>>
{
    public async Task<Response<ListPaymentCodeResponse>> Handle(ListPaymentCodeRequest request, CancellationToken cancellationToken)
    {
        var accountAttributes = await IdentityGrpcClient.GetAccountAttributes(request.AccountId, cancellationToken);
        if (accountAttributes is null || accountAttributes.Attributes.Count == 0)
        {
            return new Response<ListPaymentCodeResponse>();
        }

        var attributes = accountAttributes.Attributes.ToDictionary(a => a.Key);
        
        var paymentCodes = await aytemizCrmService.ListMobilePaymentCodes(new ListMobilePaymentCodesRequest(attributes["MobileNumber"].Value, Convert.ToInt16(attributes["CustomerId"].Value)));
        if (!paymentCodes.Success)
        {
            return new Response<ListPaymentCodeResponse>(false,paymentCodes.Errors);
        }

        var response = mapper.Map<ListPaymentCodeResponse>(paymentCodes.Data);
        response.Filter = request.Filter.ToString();
        
        return new Response<ListPaymentCodeResponse>(response);
    }
}