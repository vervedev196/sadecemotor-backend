using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.QuestionAndAnswers.Create;

public class CreateQuestionAndAnswerResponseMapping : Profile
{
    public CreateQuestionAndAnswerResponseMapping()
    {
        CreateMap<QuestionAndAnswer, CreateQuestionAndAnswerResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.QuestionAndAnswerId))
            .ReverseMap();
    }
}