using AutoMapper;
using MediatR;
using Newtonsoft.Json;
using Payments.API.Exceptions;
using Payments.Data.Relational.Entities;
using Payments.Data.Relational.Interfaces;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Services;
using SadeceMotor.Shared.Services.MsuPayment;
using SadeceMotor.Shared.Services.MsuPayment.RequestModels;
using Serilog;

namespace Payments.API.Features.Aytemiz.MakePayment;

public class  AytemizMakePaymentRequestHandler(IMsuPaymentService msuPaymentService, IAytemizPaymentRepository paymentRepository, ILogger<AytemizMakePaymentRequestHandler> logger) : IRequestHandler<AytemizMakePaymentRequest,AytemizMakePaymentResponse>
{
    public async Task<AytemizMakePaymentResponse> Handle(AytemizMakePaymentRequest request, CancellationToken cancellationToken)
    {

        var account = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (account == null)
        {
            //TODO Add Error message
            throw new AccountNotFoundException(string.Empty);
        }

        var accountAttributes = await IdentityGrpcClient.GetAccountAttributes(request.AccountId, cancellationToken);
        var customerId = accountAttributes.Attributes.FirstOrDefault(a => a.Key == "CustomerId")?.Value;
        var plate = request.PlateNumber;

        //create payment record
        var payment = new AytemizPayment(request.AccountId);
        payment.SetPlate(plate);
        payment.SetAytemizId(customerId);
        payment.SetStep("initial");
        payment.SetAmount(request.Amount.GetValueOrDefault(0));
        
        logger.LogInformation("Creating session_token for user:{AccountEmail} with amount:{Amount}", account.Email,request.Amount);

        paymentRepository.Add(payment);
        await paymentRepository.SaveAsync(cancellationToken);

        //create sessionToken
        var sessionTokenRequest = new SessionTokenRequest(payment.AytemizPaymentId);
        sessionTokenRequest.SetCustomer(account.FirstName, account.Phone, account.Email);
        sessionTokenRequest.SetAmount(request.Amount.GetValueOrDefault());
        sessionTokenRequest.SetSaveCard(request.SaveCard.GetValueOrDefault(false));
        sessionTokenRequest.SetReturnUrl($"{ApiConfigurationConstants.PaymentUrl}/aytemiz/confirm");
        
        var sessionTokenResult = await msuPaymentService.SessionToken(sessionTokenRequest);
        if (!sessionTokenResult.Success || sessionTokenResult.Data?.SessionToken == null)
        {
            payment.SetStatus(false,string.Join(';',sessionTokenResult.Errors ?? [sessionTokenResult.Data?.ResponseCode, sessionTokenResult.Data?.ResponseMsg, sessionTokenResult.Data?.ErrorCode, sessionTokenResult.Data?.ErrorMsg]));
            paymentRepository.Update(payment);
            await paymentRepository.SaveAsync(cancellationToken);

            logger.LogError("Session token creation error for User: {Email}, with Amount:{Amount}", account.Email, request.Amount);
            return new AytemizMakePaymentResponse
            {
                Success = false,
                ErrorMessage = "SessionToken Error"
            };
        }
        
        payment.SetStep("session_token");
        payment.SetSessionToken(sessionTokenResult.Data.SessionToken);
        paymentRepository.Update(payment);
        await paymentRepository.SaveAsync(cancellationToken);
        
        if (string.IsNullOrEmpty(request.CardToken)) 
        {
            //Send new card preAuth
            logger.LogInformation("Sending PreAuthWithNewCard for user:{AccountEmail} with amount:{Amount}", account.Email,request.Amount);

            var preAuthRequest = new PreAuthWithNewCardRequest(sessionTokenResult.Data?.SessionToken!);
            preAuthRequest.SetCard(request.CardOwner, request.Pan, request.CVV.Value, request.ExpiryMonth.Value, request.ExpiryYear.Value);

            var preAuthResult = await msuPaymentService.PreAuthWithNewCard(preAuthRequest);
            
            payment.SetStep("pre_auth");
            payment.SetPreAuthRequest(preAuthRequest.GetJson());
            payment.SetPreAuthResponse(JsonConvert.SerializeObject(preAuthResult.Data));
            
            if (!preAuthResult.Success)
            {
                payment.SetStatus(false,string.Join(';',preAuthResult.Errors));
                paymentRepository.Update(payment);
                await paymentRepository.SaveAsync(cancellationToken);

                //TODO Add Error message
                logger.LogError("Error on PreAuth for user:{AccountEmail} with amount:{Amount}", account.Email,request.Amount);
                return new AytemizMakePaymentResponse
                {
                    Success = false,
                    ErrorMessage = "PreAuth Error"
                };
            }

            paymentRepository.Update(payment);
            await paymentRepository.SaveAsync(cancellationToken);
        
            //return html
            return new AytemizMakePaymentResponse
            {
                Success = true,
                RedirectUrl = preAuthResult.Data
            };
            
        }
        else
        {
            //Send saved card preAuth
            var preAuthRequest = new PreAuthWithSavedCardRequest(payment.AytemizPaymentId);
            preAuthRequest.SetCardToken(request.CardToken);
            preAuthRequest.SetSessionToken(sessionTokenResult.Data?.SessionToken!);
            preAuthRequest.SetAmount(request.Amount.GetValueOrDefault());
            preAuthRequest.SetCustomer(customerId);

            var preAuthResult = await msuPaymentService.PreAuthWithSavedCard(preAuthRequest);
            
            payment.SetStep("pre_auth");
            payment.SetPreAuthRequest(preAuthRequest.GetRequestObject());
            payment.SetPreAuthResponse(preAuthResult.Data);
            
            if (!preAuthResult.Success)
            {
                payment.SetStatus(false,string.Join(';',preAuthResult.Errors));
                paymentRepository.Update(payment);
                await paymentRepository.SaveAsync(cancellationToken);

                logger.LogError("Error on PreAuthWithSavedCard for user:{AccountEmail} with amount:{Amount}", account.Email,request.Amount);
                return new AytemizMakePaymentResponse
                {
                    Success = false,
                    ErrorMessage = "PreAuth Error"
                };
            }

            paymentRepository.Update(payment);
            await paymentRepository.SaveAsync(cancellationToken);
        
            //return html
            return new AytemizMakePaymentResponse
            {
                Success = true,
                RedirectUrl = preAuthResult.Data
            };
        }
    }
}