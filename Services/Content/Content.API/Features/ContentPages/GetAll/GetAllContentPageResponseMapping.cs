using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.ContentPages.GetAll;

public class GetAllContentPageResponseMapping : Profile
{
    public GetAllContentPageResponseMapping()
    {
        CreateMap<ContentPage, GetAllContentPageResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ContentPageId))
            .ReverseMap();
    }
}