using System.Globalization;
using AutoMapper;
using ClassifiedAds.Data.Relational.ValueObjects;

namespace ClassifiedAds.API.Features.Reports.GetActivePassiveAcceleratePackageGroupByDate;

public class GetActivePassiveAcceleratePackageGroupByDateResponseMapping : Profile
{
    public GetActivePassiveAcceleratePackageGroupByDateResponseMapping()
    {
        CreateMap<ActivePassiveAcceleratePackageGroupByDate, GetActivePassiveAcceleratePackageGroupByDateResponse>()
            .ForMember(dest => dest.ActiveAcceleratePackageCount, opt => opt.MapFrom(src => src.ActiveCount))
            .ForMember(dest => dest.PassiveAcceleratePackageCount, opt => opt.MapFrom(src => src.PassiveCount))
            .ForMember(dest => dest.IntervalStartDate, opt => opt.MapFrom(src => src.Week != 0 ? ISOWeek.ToDateTime(src.Year, src.Week, DayOfWeek.Monday) : src.Day == 0 ? new DateTime(src.Year, src.Month, 1) : new DateTime(src.Year, src.Month, src.Day)))
            .ForMember(dest => dest.IntervalEndDate, opt => opt.MapFrom(src => src.Week != 0 ? ISOWeek.ToDateTime(src.Year, src.Week, DayOfWeek.Sunday).AddDays(1).AddSeconds(-1) : src.Day == 0 ? new DateTime(src.Year, src.Month, 1).AddMonths(1).AddSeconds(-1) : new DateTime(src.Year, src.Month, src.Day).AddDays(1).AddSeconds(-1)))
            .ReverseMap();
    }
}