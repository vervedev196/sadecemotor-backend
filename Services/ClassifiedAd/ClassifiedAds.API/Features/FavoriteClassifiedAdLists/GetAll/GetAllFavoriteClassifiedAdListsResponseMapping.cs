using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Extensions;

namespace ClassifiedAds.API.Features.FavoriteClassifiedAdLists.GetAll;

public class GetAllFavoriteClassifiedAdListsResponseMapping : Profile
{
    public GetAllFavoriteClassifiedAdListsResponseMapping()
    {
        CreateMap<FavoriteClassifiedAdList, GetAllFavoriteClassifiedAdListsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.FavoriteClassifiedAdListId))
            .ForMember(dest => dest.ListingCount, opt => opt.MapFrom(src => src.FavoriteClassifiedAds.Count))
            .ForMember(dest => dest.CoverImage, opt =>
            {
                opt.Condition(c => c.FavoriteClassifiedAds?.FirstOrDefault(a => a.ClassifiedAd.Media.Any(b => b.IsCover))?.ClassifiedAd?.Media?.Any() ?? false);
                opt.MapFrom(src =>
                    src.FavoriteClassifiedAds.FirstOrDefault(a => a.ClassifiedAd.Media.Any(b => b.IsCover)).ClassifiedAd.Media.FirstOrDefault(f => f.IsCover).Url
                        .ToAbsoluteUrl());
            })
            .ReverseMap();
    }
}