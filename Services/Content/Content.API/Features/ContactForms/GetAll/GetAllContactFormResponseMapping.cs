using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.ContactForms.GetAll;

public class GetAllContactFormResponseMapping : Profile
{
    public GetAllContactFormResponseMapping()
    {
        CreateMap<ContactForm, GetAllContactFormResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ContactFormId))
            .ReverseMap();
    }
}