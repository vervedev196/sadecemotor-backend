using MediatR;
using Microsoft.FeatureManagement;
using Payments.API.Services.HangiKredi;

namespace Payments.API.Features.HangiKredi.InstallmentsByAmount;

public class CreditInstallmentByAmountRequestHandler(IHangiKrediService service,IFeatureManager featureManager) : IRequestHandler<CreditInstallmentByAmountRequest, CreditInstallmentByAmountResponse>
{
    
    public async Task<CreditInstallmentByAmountResponse> Handle(CreditInstallmentByAmountRequest request, CancellationToken cancellationToken)
    {
        if (!await featureManager.IsEnabledAsync("EnableHangiKredi"))
        {
            return new CreditInstallmentByAmountResponse();
        }

        var response = await service.CreditInstallmentsByAmount(request.CategoryId, request.Amount, cancellationToken);

        return response;
    }
}