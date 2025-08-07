using AutoMapper;
using MediatR;
using Microsoft.FeatureManagement;
using Payments.API.Services.HangiKredi;

namespace Payments.API.Features.HangiKredi.ProductList;

public class CreditProductListRequestHandler(IHangiKrediService service,IFeatureManager featureManager, IMapper mapper) : IRequestHandler<CreditProductListRequest, CreditProductListResponse>
{
    
    public async Task<CreditProductListResponse> Handle(CreditProductListRequest request, CancellationToken cancellationToken)
    {
        if (!await featureManager.IsEnabledAsync("EnableHangiKredi"))
        {
            return new CreditProductListResponse();
        }

        var result = await service.ProductList(request,cancellationToken);
        var response = mapper.Map<CreditProductListResponse>(result);
        return response;
    }

}