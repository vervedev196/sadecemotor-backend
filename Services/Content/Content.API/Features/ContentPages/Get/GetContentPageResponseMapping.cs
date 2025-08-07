using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.ContentPages.Get;

public class GetContentPageResponseMapping : Profile
{
    public GetContentPageResponseMapping()
    {
        CreateMap<ContentPage, GetContentPageResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ContentPageId))
            .ReverseMap();
    }
}