using MediatR;
using Microsoft.FeatureManagement;
using Payments.API.Services.HangiKredi;

namespace Payments.API.Features.HangiKredi.CreditTypes;

public class CreditTypeRequestHandler(IHangiKrediService service, IFeatureManager featureManager)
    : IRequestHandler<CreditTypeRequest, CreditTypeResponse>
{
    public async Task<CreditTypeResponse> Handle(CreditTypeRequest request, CancellationToken cancellationToken)
    {
        if (!await featureManager.IsEnabledAsync("EnableHangiKredi"))
        {
            return new CreditTypeResponse();
        }

        var response = await service.CreditTypes(cancellationToken);
        var allowedTypes = new List<int> { 1, 3 };
        response.data = response.data.Where(a => allowedTypes.Contains(a.Id)).ToList();

        return response;
    }
}