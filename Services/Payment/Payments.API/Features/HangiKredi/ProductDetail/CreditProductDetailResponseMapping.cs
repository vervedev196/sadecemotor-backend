using AutoMapper;
using Payments.API.Services.HangiKredi;

namespace Payments.API.Features.HangiKredi.ProductDetail;

public class CreditProductDetailResponseMapping : Profile
{
    public CreditProductDetailResponseMapping()
    {
        CreateMap<CreditServiceProductDetailResponse, CreditProductDetailResponse>().ForMember(dest => dest.Data, 
            opt => opt.MapFrom(src => src.Product));
        CreateMap<CreditServiceProductDetail, CreditProductDetail>();
        CreateMap<CreditServiceProductPaymentPlan, CreditProductPaymentPlan>();
        CreateMap<CreditServiceRedirectProduct, RedirectProduct>();

        
        CreateMap<HangiKrediResponse, CreditProductDetailResponse>();
    }
}