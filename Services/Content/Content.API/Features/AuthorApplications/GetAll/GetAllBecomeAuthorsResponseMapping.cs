using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.AuthorApplications.GetAll;

public class GetAllBecomeAuthorsResponseMapping : Profile
{
    public GetAllBecomeAuthorsResponseMapping()
    {
        CreateMap<AuthorApplication, GelAllBecomeAuthorsResponse>()
            .ForMember(m => m.Id, o => o.MapFrom(s => s.AuthorApplicationId))
            .ReverseMap();
    }
}