using MediatR;
using Payments.API.Constants;
using Payments.API.Exceptions;
using Payments.Data.Relational.Interfaces;
using Payments.Data.Relational.Specifications.AytemizPayments;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using SadeceMotor.Shared.Services.Aytemiz;
using SadeceMotor.Shared.Services.Aytemiz.RequestModels;
using SadeceMotor.Shared.Services.Aytemiz.ResponseModels;
using Serilog;

namespace Payments.API.Features.Aytemiz.CancelPaymentCode;

public class CancelPaymentCodeRequestHandler(IAytemizCrmService aytemizCrmService, IAytemizPaymentRepository paymentRepository, ILogger<CancelPaymentCodeRequestHandler> logger) : IRequestHandler<CancelPaymentCodeRequest,Response<CancelPaymentCodeResponse>>
{
    public async Task<Response<CancelPaymentCodeResponse>> Handle(CancelPaymentCodeRequest request, CancellationToken cancellationToken)
    {
        var accountAttributes = await IdentityGrpcClient.GetAccountAttributes(request.AccountId, cancellationToken);
        if (accountAttributes is null)
        {
            throw new AytemizAccountNotFoundException(ErrorMessages.AytemizAccountNotFound);
        }

        logger.LogWarning("cancelling aytemiz-payment-code {RequestPaymentCode} for account: {RequestAccountId}", request.PaymentCode, request.AccountId);

        var aytemizRequest = new CancelMobilePaymentCodeRequest
        {
            PaymentCode = request.PaymentCode,
            CustomerId = Convert.ToInt32(accountAttributes.Attributes.ToDictionary(a=>a.Key)["CustomerId"].Value)
        };

        var result = await aytemizCrmService.CancelMobilePaymentCode(aytemizRequest);
        if (!result.Success)
        {
            return new Response<CancelPaymentCodeResponse>(false, result.Errors);
        }
        
        var aytemizPayment = paymentRepository.Get(new GetAytemizPaymentsByAccountIdAndCodeSpecification(request.AccountId, request.PaymentCode));
        if (aytemizPayment is not null)
        {
            aytemizPayment.SetStep("cancelled");
            paymentRepository.Update(aytemizPayment);
            await paymentRepository.SaveAsync(cancellationToken);
            Log.Warning("cancelled aytemiz-payment-code {RequestPaymentCode} for aytemiz_payment with id : {AytemizPaymentId}", request.PaymentCode, aytemizPayment.AytemizPaymentId);

        }

        return new Response<CancelPaymentCodeResponse>(new CancelPaymentCodeResponse(result.Data.PaymentCode, (AytemizPaymentCodeStatus)result.Data.PaymentCodeStatus));
    }
}