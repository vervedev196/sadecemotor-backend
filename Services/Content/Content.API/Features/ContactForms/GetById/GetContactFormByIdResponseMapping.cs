using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.ContactForms.GetById;

public class GetContactFormByIdResponseMapping : Profile
{
    public GetContactFormByIdResponseMapping()
    {
        CreateMap<ContactForm, GetContactFormByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ContactFormId))
            .ReverseMap();
    }
}