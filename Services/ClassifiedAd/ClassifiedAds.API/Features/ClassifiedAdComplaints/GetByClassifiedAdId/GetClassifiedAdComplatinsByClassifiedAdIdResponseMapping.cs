using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.ClassifiedAdComplaints.GetByClassifiedAdId;

public class GetClassifiedAdComplatinsByClassifiedAdIdResponseMapping : Profile
{
    public GetClassifiedAdComplatinsByClassifiedAdIdResponseMapping()
    {
        CreateMap<ClassifiedAdComplaint, GetClassifiedAdComplatinsByClassifiedAdIdResponse>()
            .ForMember(dest => dest.ComplaintDate, opt => opt.MapFrom(src => src.CreatedUtc))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ClassifiedAdComplaintId))
            .ReverseMap();
    }
}