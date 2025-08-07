using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using SadeceMotor.Shared.Services.MsuPayment;
using SadeceMotor.Shared.Services.MsuPayment.RequestModels;

namespace Payments.API.Features.Aytemiz.SessionToken;

public class AytemizSessionTokenRequestHandler(IMsuPaymentService msuPaymentService, IMapper mapper) : IRequestHandler<AytemizSessionTokenRequest,Response<AytemizSessionTokenResponse>>
{
    public async Task<Response<AytemizSessionTokenResponse>> Handle(AytemizSessionTokenRequest request, CancellationToken cancellationToken)
    {
        var paymentId = Guid.NewGuid();
        
        var user = await IdentityGrpcClient.GetAccountById(request.UserId, cancellationToken);
        
        var sessionTokenRequest = new SessionTokenRequest(paymentId);
        sessionTokenRequest.SetCustomer(user.FirstName,user.Phone,user.Email);
        sessionTokenRequest.SetAmount(request.Amount);
        sessionTokenRequest.SetSaveCard(false);
        sessionTokenRequest.SetReturnUrl("www.sadecemotor.com");
        
        var result = await msuPaymentService.SessionToken(sessionTokenRequest);

        var response = mapper.Map<Response<AytemizSessionTokenResponse>>(result);
        return response;
    }
}