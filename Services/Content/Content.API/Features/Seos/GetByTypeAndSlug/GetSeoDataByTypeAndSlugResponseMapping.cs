using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.Seos.GetByTypeAndSlug;

public class GetSeoDataByTypeAndSlugResponseMapping : Profile
{
    public GetSeoDataByTypeAndSlugResponseMapping()
    {
        CreateMap<SeoData, GetSeoDataByTypeAndSlugResponse>().ReverseMap();
    }
}