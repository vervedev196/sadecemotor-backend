using AutoMapper;
using Content.API.Data.Entities;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.Courses.StudentComments;

public class StudentCommentsResponseMapping : Profile
{
    public StudentCommentsResponseMapping()
    {
        CreateMap<StudentComment, GetAllStudentCommentsResponse>()
            .ForMember(dest => dest.StudentImageUrl, opt => opt.MapFrom(src => src.StudentImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}