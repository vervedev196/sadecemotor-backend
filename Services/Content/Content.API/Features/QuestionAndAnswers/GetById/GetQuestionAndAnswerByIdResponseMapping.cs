using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.QuestionAndAnswers.GetById;

public class GetQuestionAndAnswerByIdResponseMapping : Profile
{
    public GetQuestionAndAnswerByIdResponseMapping()
    {
        CreateMap<QuestionAndAnswer, GetQuestionAndAnswerByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.QuestionAndAnswerId))
            .ReverseMap();
    }
}