using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.Create;

public class CreateFavoriteClassifiedAdListResponseMapping : Profile
{
    public CreateFavoriteClassifiedAdListResponseMapping()
    {
        CreateMap<FavoriteClassifiedAdList, CreateFavoriteClassifiedAdListResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.FavoriteClassifiedAdListId))
            .ReverseMap();
    }
}