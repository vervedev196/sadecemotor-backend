using AutoMapper;
using Content.API.Data.Entities;
using Content.API.Enums;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.Courses.AccountCourses;

public class GetAccountCoursesResponseMapping : Profile
{
    public GetAccountCoursesResponseMapping()
    {
        CreateMap<CourseAccount, GetAccountCoursesResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CourseId))
            .ForMember(dest => dest.IsFree, opt => opt.MapFrom(src => src.Price.Amount == 0))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Course.CourseType))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Course.Title))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Course.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.TotalDuration, opt => opt.MapFrom(src => src.Course.TotalDuration))
            .ForMember(dest => dest.TotalStudentCount, opt => opt.MapFrom(src => src.Course.CourseAccounts.Count(ca => ca.Status == CourseAccountStatusType.Active)))
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Course.Location))
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.Course.StartDate))
            .ForMember(dest => dest.LastLessonId, opt => opt.MapFrom(src => src.LastLessonId));
    }
}