using MediatR;
using Newtonsoft.Json;
using Payments.API.Exceptions;
using Payments.Data.Relational.Interfaces;
using Payments.Data.Relational.Specifications.AytemizPayments;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Services;
using SadeceMotor.Shared.Services.Aytemiz;
using SadeceMotor.Shared.Services.Aytemiz.RequestModels;

namespace Payments.API.Features.Aytemiz.AytemizCallback;

public class AytemizCallbackRequestHandler(IAytemizPaymentRepository aytemizPaymentRepository, IAytemizCrmService aytemizCrmService, ILogger<AytemizCallbackRequestHandler> logger) : IRequestHandler<AytemizCallbackRequest,AytemizCallbackResponse>
{
    public async Task<AytemizCallbackResponse> Handle(AytemizCallbackRequest request, CancellationToken cancellationToken)
    {
        var aytemizPayment = aytemizPaymentRepository.Get(new GetAytemizPaymentsByIdSpecification(Guid.Parse(request.merchantPaymentId)));
        if (aytemizPayment == null)
        {
            // error
            throw new PaymentFailedException($"Payment with Id {request.merchantPaymentId} not found");
        }
        
        string? errorText = null;

        var accountAttributes = await IdentityGrpcClient.GetAccountAttributes(aytemizPayment.AccountId, cancellationToken);
        var attributes = accountAttributes.Attributes.ToDictionary(a => a.Key);

        
        
        aytemizPayment.SetCallbackRequest(JsonConvert.SerializeObject(request));

        if (request.responseCode.Trim() != "00")
        {
            // payment error 
            aytemizPayment.SetStep("callback");
            aytemizPayment.SetStatus(false,$"ResponseCode:{request.responseCode}, Message: {request.responseMsg}");
            aytemizPayment.SetCompleted();
            aytemizPaymentRepository.Update(aytemizPayment);
            await aytemizPaymentRepository.SaveAsync(cancellationToken);
            
            return new AytemizCallbackResponse
            {
                Success = false,
                ErrorMessage = request.responseMsg,
                RedirectUrl = $"{ApiConfigurationConstants.PaymentUrl}/aytemiz/success?paymentId={aytemizPayment.AytemizPaymentId}&error={request.responseCode}"
            };
        }

        // generate payment Code
        var mobilePaymentCodeRequest = new GenerateMobilePaymentCodeRequest
        {
            MobilePhone = attributes["MobileNumber"].Value,
            CustomerId = Convert.ToInt32(attributes["CustomerId"].Value),
            PlateNumber = aytemizPayment.PlateNumber,
            MoneyAmount = Convert.ToDouble(request.amount),
            PartnerTxId = aytemizPayment.AytemizTxId,
            PreAuthRequest = aytemizPayment.PreAuthRequest,
            PreAuthResponse = aytemizPayment.CallBackRequest
        };
        
        logger.LogInformation("Creating mobile-payment-code for userId:{AccountEmail} with amount:{Amount} for Plate:{PlateNumber}", aytemizPayment.AccountId, request.amount, attributes["PlateNumber"].Value);

        var generatePaymentCodeResponse = await aytemizCrmService.GenerateMobilePaymentCode(mobilePaymentCodeRequest);
        if (!generatePaymentCodeResponse.Success || generatePaymentCodeResponse.Data?.PaymentCode is null)
        {
            logger.LogInformation("Creation Error on mobile-payment-code for userId:{AccountEmail} with amount:{Amount} for Plate:{PlateNumber} with error: {Error}", aytemizPayment.AccountId, request.amount, attributes["PlateNumber"].Value, string.Join(';',generatePaymentCodeResponse.Errors ?? []));

            aytemizPayment.SetStep("generate-code");
            aytemizPayment.SetStatus(false,$"ResponseCode:{generatePaymentCodeResponse.Data?.ResponseCode ?? string.Empty}, Message: {generatePaymentCodeResponse.Data?.ResponseDescription ?? string.Empty}, Errors: { string.Join(';',generatePaymentCodeResponse.Errors ?? [])}");
            aytemizPayment.SetCompleted();
            aytemizPaymentRepository.Update(aytemizPayment);
            await aytemizPaymentRepository.SaveAsync(cancellationToken);
            
            return new AytemizCallbackResponse
            {
                Success = false,
                ErrorMessage = string.Join(';', generatePaymentCodeResponse.Errors ?? []),
                RedirectUrl = $"{ApiConfigurationConstants.PaymentUrl}/aytemiz/success?paymentId={aytemizPayment.AytemizPaymentId}&error=99"
            };
        }
        
        logger.LogInformation("mobile-payment-code created for userId:{AccountId} with code:{PaymentCode} for Plate:{PlateNumber}", aytemizPayment.AccountId, generatePaymentCodeResponse.Data?.PaymentCode.ToString(), attributes["PlateNumber"].Value);
        
        // save payment code
        aytemizPayment.SetStep("generate-code");
        aytemizPayment.SetMobilePaymentCode(generatePaymentCodeResponse.Data?.PaymentCode?.ToString(), generatePaymentCodeResponse.Data?.ExpireDate);
        aytemizPaymentRepository.Update(aytemizPayment);
        await aytemizPaymentRepository.SaveAsync(cancellationToken);

        return new AytemizCallbackResponse
        {
            Success = true,
            RedirectUrl = $"{ApiConfiguration.PaymentUrl}/aytemiz/success?paymentId={aytemizPayment.AytemizPaymentId}"
        };
    }
}