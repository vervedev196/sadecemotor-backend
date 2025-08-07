using MediatR;
using Microsoft.FeatureManagement;
using Payments.API.Services.HangiKredi;

namespace Payments.API.Features.HangiKredi.Installments;

public class CreditInstallmentRequestHandler(IHangiKrediService service,IFeatureManager featureManager) : IRequestHandler<CreditInstallmentRequest, CreditInstallmentResponse>
{
    
    public async Task<CreditInstallmentResponse> Handle(CreditInstallmentRequest request, CancellationToken cancellationToken)
    {
        if (!await featureManager.IsEnabledAsync("EnableHangiKredi"))
        {
            return new CreditInstallmentResponse();
        }

        var response = await service.CreditInstallments(request.CategoryId,cancellationToken);

        return response;
    }

}