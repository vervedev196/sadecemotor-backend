using AutoMapper;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetRelatedLinks;

public class GetRelatedLinksResponseMapping : Profile
{
    public GetRelatedLinksResponseMapping()
    {
        CreateMap<GetRelatedLinksResponse, GetRelatedLinksResponse>();
    }
}