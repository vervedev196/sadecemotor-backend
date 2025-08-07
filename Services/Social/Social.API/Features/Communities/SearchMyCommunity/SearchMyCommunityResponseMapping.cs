using AutoMapper;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Communities.SearchMyCommunity;

public class SearchMyCommunityResponseMapping : Profile
{
    public SearchMyCommunityResponseMapping()
    {
        CreateMap<Community, SearchMyCommunityResponse>()
            .ReverseMap();
    }
}