using AutoMapper;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Communities.GetAllWithSearch;

public class GetAllCommunitiesWithSearchResponseMapping : Profile
{
    public GetAllCommunitiesWithSearchResponseMapping()
    {
        CreateMap<Community, GetAllCommunitiesWithSearchResponse>()
            .ReverseMap();
    }
}