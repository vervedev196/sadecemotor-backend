using AutoMapper;
using Content.API.Data.Entities;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.Persons.GetAll;

public class GetAllPersonsResponseMapping : Profile
{
    public GetAllPersonsResponseMapping()
    {
        CreateMap<Person, GetAllPersonsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PersonId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => string.IsNullOrEmpty(src.ImageUrl) ? string.Empty : src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}