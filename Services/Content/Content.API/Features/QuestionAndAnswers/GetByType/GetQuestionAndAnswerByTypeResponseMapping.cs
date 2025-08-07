using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.QuestionAndAnswers.GetByType
{
    public class GetQuestionAndAnswerByTypeResponseMapping : Profile
    {
        public GetQuestionAndAnswerByTypeResponseMapping()
        {
            CreateMap<QuestionAndAnswer, GetQuestionAndAnswerByTypeResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.QuestionAndAnswerId))
                .ReverseMap();
        }
    }
}
