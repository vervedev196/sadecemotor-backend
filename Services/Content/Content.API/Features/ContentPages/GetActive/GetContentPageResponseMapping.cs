using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.ContentPages.GetActive;

public class GetActiveContentPageResponseMapping : Profile
{
    public GetActiveContentPageResponseMapping()
    {
        CreateMap<ContentPage, GetActiveContentPageResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ContentPageId))
            .ReverseMap();
    }
}