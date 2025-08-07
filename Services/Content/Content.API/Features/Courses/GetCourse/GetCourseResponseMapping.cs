using AutoMapper;
using Content.API.Data.Entities;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.Courses.GetCourse;

public class GetCourseResponseMapping : Profile
{
    public GetCourseResponseMapping()
    {
        CreateMap<Course, GetCourseResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CourseId))
            .ForMember(dest => dest.IsFree, opt => opt.MapFrom(src => src.Price.Amount == 0))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.CourseStatus))
            .ForMember(dest => dest.Trainer, opt => opt.MapFrom(src => new GetCourseResponseGetCourseTrainerResponse
            {
                Id = src.Trainer.TrainerId,
                Title = src.Trainer.Title,
                Name = src.Trainer.Name,
                Surname = src.Trainer.Surname,
                ImageUrl = string.IsNullOrEmpty(src.Trainer.ImageUrl) ? "" : src.Trainer.ImageUrl.ToAbsoluteUrl()
            }))
            .ForMember(dest => dest.Lessons, opt => opt.MapFrom(src => src.Lessons.Select(lesson => new GetCourseResponseGetCourseResponseLesson
            {
                Id = lesson.LessonId,
                Title = lesson.Title,
                Duration = lesson.Duration,
                VideoCode = lesson.VideoCode,
                Status = lesson.Status,
                Order = lesson.Order
            }).ToList()))
            .ReverseMap();
    }
}