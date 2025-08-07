using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.QuestionAndAnswers.GetAll;

public class GetAllQuestionAndAnswersResponseMapping : Profile
{
    public GetAllQuestionAndAnswersResponseMapping()
    {
        CreateMap<QuestionAndAnswer, GetAllQuestionAndAnswersResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.QuestionAndAnswerId))
            .ReverseMap();
    }
}