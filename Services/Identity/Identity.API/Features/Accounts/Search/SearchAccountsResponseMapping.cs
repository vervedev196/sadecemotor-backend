using AutoMapper;
using Identity.Data.ElasticSearch.Entities;

namespace Identity.API.Features.Accounts.Search;

public class SearchAccountsResponseMapping : Profile
{
    public SearchAccountsResponseMapping()
    {
        CreateMap<Account, SearchAccountsResponse>()
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
            .ForMember(dest => dest.MembershipDate, opt => opt.MapFrom(src => src.CreatedUtc))
            .ReverseMap();
    }
}