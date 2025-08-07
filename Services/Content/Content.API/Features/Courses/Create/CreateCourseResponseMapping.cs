using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.Courses.Create;

public class CreateCourseResponseMapping : Profile
{
    public CreateCourseResponseMapping()
    {
        CreateMap<Course, CreateCourseResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CourseId))
            .ReverseMap();
    }
}