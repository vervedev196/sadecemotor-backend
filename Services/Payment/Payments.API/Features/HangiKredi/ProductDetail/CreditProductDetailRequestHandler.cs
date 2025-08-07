using AutoMapper;
using MediatR;
using Microsoft.FeatureManagement;
using Payments.API.Services.HangiKredi;

namespace Payments.API.Features.HangiKredi.ProductDetail;

public class CreditProductDetailRequestHandler(IHangiKrediService service,IFeatureManager featureManager, IMapper mapper) : IRequestHandler<CreditProductDetailRequest,CreditProductDetailResponse>
{
    public async Task<CreditProductDetailResponse> Handle(CreditProductDetailRequest request, CancellationToken cancellationToken)
    {
        if (!await featureManager.IsEnabledAsync("EnableHangiKredi"))
        {
            return new CreditProductDetailResponse();
        }

        var result = await service.ProductDetail(request.CategoryId,request.ProductId,request.Amount,request.Installment,cancellationToken);
        var response = mapper.Map<CreditProductDetailResponse>(result);
        return response;
    }
}