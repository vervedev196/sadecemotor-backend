using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAds.Create;

public class CreateFavoriteClassifiedAdResponseMapping : Profile
{
    public CreateFavoriteClassifiedAdResponseMapping()
    {
        CreateMap<FavoriteClassifiedAd, CreateFavoriteClassifiedAdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.FavoriteClassifiedAdId))
            .ReverseMap();
    }
}