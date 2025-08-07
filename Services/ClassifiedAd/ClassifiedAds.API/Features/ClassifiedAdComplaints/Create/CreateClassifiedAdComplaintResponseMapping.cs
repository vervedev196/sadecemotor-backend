using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.ClassifiedAdComplaints.Create;

public class CreateClassifiedAdComplaintResponseMapping : Profile
{
    public CreateClassifiedAdComplaintResponseMapping()
    {
        CreateMap<ClassifiedAdComplaint, CreateClassifiedAdComplaintResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdComplaintId))
            .ReverseMap();
    }
}