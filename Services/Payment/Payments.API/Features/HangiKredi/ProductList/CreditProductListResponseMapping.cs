using AutoMapper;
using Payments.API.Services.HangiKredi;

namespace Payments.API.Features.HangiKredi.ProductList;

public class CreditProductListResponseMapping : Profile
{
    public CreditProductListResponseMapping()
    {
        CreateMap<CreditServiceProductListRespone, CreditProductListResponse>()
            .ForMember(dest => dest.Data, 
                opt => opt.MapFrom(src => src.Product));
        CreateMap<CreditServiceProductDetail, CreditProductResponse>().ReverseMap();
        CreateMap<CreditServiceRedirectProduct, RedirectProduct>().ReverseMap();
        CreateMap<HangiKrediResponse, CreditServiceProductListRespone>();
    }
}