using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.VehicleTypes.GetAll;

public class GetAllResponseMapping : Profile
{
    public GetAllResponseMapping()
    {
        CreateMap<VehicleType, GetAllResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.VehicleTypeId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}