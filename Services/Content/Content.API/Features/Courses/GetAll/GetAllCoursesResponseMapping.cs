using AutoMapper;
using Content.API.Data.Entities;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.Courses.GetAll;

public class GetAllCoursesResponseMapping : Profile
{
    public GetAllCoursesResponseMapping()
    {
        CreateMap<Course, GetAllCoursesResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CourseId))
            .ForMember(dest => dest.IsFree, opt => opt.MapFrom(src => src.Price.Amount == 0))
            .ForMember(dest => dest.TotalStudentCount, opt => opt.MapFrom(src => src.CourseAccounts.Count))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug))
            .ForMember(dest => dest.Trainer, opt => opt.MapFrom(src => src.Trainer))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.CourseType))
            .ForMember(dest => dest.DiscountedPrice, opt => opt.MapFrom(src => src.Price.Amount != src.DiscountedPrice.Amount ? src.DiscountedPrice : null))
            .ReverseMap();

        CreateMap<Trainer, GetAllCoursesTrainerResponse>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Surname, opt => opt.MapFrom(src => src.Surname))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();

    }
}