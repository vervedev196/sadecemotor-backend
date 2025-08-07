using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.Courses.Search;

public class SearchCourseResponseMapping : Profile
{
    public SearchCourseResponseMapping()
    {
        CreateMap<Course, SearchCourseResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CourseId))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.CourseType))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.CourseStatus))
            .ForMember(dest => dest.Trainer, opt => opt.MapFrom(src => new SearchCourseTrainerResponse
            {
                Title = src.Trainer.Title,
                Name = src.Trainer.Name,
                Surname = src.Trainer.Surname
            }))
            .ReverseMap();
    }
}

public class SearchCourseTrainerResponse
{
    public string Title { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
}