using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.QuestionAndAnswers.Search;

public class SearchQuestionAndAnswersResponseMapping : Profile
{
    public SearchQuestionAndAnswersResponseMapping()
    {
        CreateMap<QuestionAndAnswer, SearchQuestionAndAnswersResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.QuestionAndAnswerId))
            .ReverseMap();
    }
}