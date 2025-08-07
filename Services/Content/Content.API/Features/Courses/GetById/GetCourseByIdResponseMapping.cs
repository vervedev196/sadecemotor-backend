using AutoMapper;
using Content.API.Data.Entities;
using Content.API.Enums;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.Courses.GetById;

public class GetCourseByIdResponseMapping : Profile
{
    public GetCourseByIdResponseMapping()
    {
        CreateMap<Course, GetCourseByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CourseId))
            .ForMember(dest => dest.IsFree, opt => opt.MapFrom(src => src.Price.Amount == 0))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.CourseStatus))
            .ForMember(dest => dest.IsPurchasable, opt => opt.MapFrom(src => src.StartDate >= DateTime.UtcNow.Date && src.Price.Amount > 0))
            .ForMember(dest => dest.Trainer, opt => opt.MapFrom(src => new TrainerResponse
            {
                Id = src.Trainer.TrainerId,
                Name = src.Trainer.Name,
                Surname = src.Trainer.Surname,
                ImageUrl = src.Trainer.ImageUrl.ToAbsoluteUrl(),
                Title = src.Trainer.Title
            }))
            .ForMember(dest => dest.Lessons, opt => opt.MapFrom(src => src.Lessons.Select(lesson => new LessonResponse
            {
                Id = lesson.LessonId,
                Title = lesson.Title,
                Duration = lesson.Duration,
                VideoCode = lesson.VideoCode,
                Status = lesson.Status,
                Order = lesson.Order,
                ImageUrl = lesson.ImageUrl.ToAbsoluteUrl()
            }).ToList()))
            .ReverseMap();

        CreateMap<CourseAccount, CourseAccountResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CourseAccountId))
            .ForMember(dest => dest.IsCompleted, opt => opt.MapFrom(src => src.IsCompleted))
            .ForMember(dest => dest.LastLessonId, opt => opt.MapFrom(src => src.LastLessonId))
            .ForMember(dest => dest.LastLessonTime, opt => opt.MapFrom(src => src.LastLessonTime))
            .ReverseMap();
    }
}