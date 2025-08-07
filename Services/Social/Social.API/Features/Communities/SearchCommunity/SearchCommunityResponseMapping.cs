using AutoMapper;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Communities.SearchCommunity;

public class SearchCommunityResponseMapping : Profile
{
    public SearchCommunityResponseMapping()
    {
        CreateMap<Community, SearchCommunityResponse>()
            .ReverseMap();
    }
}