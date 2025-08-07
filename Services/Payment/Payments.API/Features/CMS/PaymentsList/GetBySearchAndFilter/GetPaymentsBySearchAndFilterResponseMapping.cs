using AutoMapper;
using Payments.Data.Relational.Entities;

namespace Payments.API.Features.CMS.PaymentsList.GetBySearchAndFilter;

public class GetPaymentsBySearchAndFilterResponseMapping : Profile
{
    public GetPaymentsBySearchAndFilterResponseMapping()
    {
        CreateMap<Payment, GetPaymentsBySearchAndFilterResponse>()
            .ForMember(dest => dest.AccountId, opt => opt.MapFrom(src => src.CustomerId))
            .ForMember(dest => dest.ModuleItemId, opt => opt.MapFrom(src => src.Cart.ModuleItemId))
            .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
            .ForMember(dest => dest.CardNumber, opt => opt.MapFrom(src => src.CardNumber))
            .ForMember(dest => dest.ItemNames, opt => opt.MapFrom(src => src.Cart.CartItems.Select(a => a.ItemName).ToList()))
            .ReverseMap();
    }
}