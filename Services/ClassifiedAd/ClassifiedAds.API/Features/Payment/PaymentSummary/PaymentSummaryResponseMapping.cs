using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;

namespace ClassifiedAds.API.Features.Payment.PaymentSummary;

public class PaymentSummaryResponseMapping : Profile
{
    public PaymentSummaryResponseMapping()
    {
        CreateMap<ClassifiedAd, PaymentSummaryResponse>()
            .ForMember(dest => dest.ListingId, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ForMember(dest => dest.ListingNumber, opt => opt.MapFrom(src => src.ClassifiedAdNumber))
            .ForMember(dest => dest.Items, opt =>
            {
                opt.Condition(c => c.AdAcceleratePackages.Count > 0);
                opt.MapFrom(src => src.AdAcceleratePackages.Where(w =>
                    w.Status == ClassifiedAdAcceleratePackageStatus.PendingPayment));
            })
            .ReverseMap();

        CreateMap<ClassifiedAdAcceleratePackage, PaymentSummaryItem>()
            .ForMember(dest => dest.ListingAcceleratePackageId, opt => opt.MapFrom(src => src.ClassifiedAdAcceleratePackageId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.AcceleratePackagePrice.AcceleratePackage.Name))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
            .ReverseMap();
    }    
}