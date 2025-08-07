using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Specifications.QuestionAndAnswers;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.QuestionAndAnswers.GetByType
{
    public class GetQuestionAndAnswerByTypeRequestHandler(IQuestionAndAnswerRepository questionAndAnswerRepository, IMapper mapper) : 
        IRequestHandler<GetQuestionAndAnswerByTypeRequest, Response<List<GetQuestionAndAnswerByTypeResponse>>>
    {
        public Task<Response<List<GetQuestionAndAnswerByTypeResponse>>> Handle(GetQuestionAndAnswerByTypeRequest request, CancellationToken cancellationToken)
        {
            // TODO: should be removed
            var moduleType = request.ModuleType == Enums.QuestionAnswerModuleType.Motopark ? QuestionAnswerModuleType.Marketplace : request.ModuleType;

            var questionAndAnswersSpecification = new GetQuestionAndAnswerByTypeSpecification(moduleType);
            var questionAndAnswers = questionAndAnswerRepository.GetAll(questionAndAnswersSpecification);

            var result = mapper.Map<List<GetQuestionAndAnswerByTypeResponse>>(questionAndAnswers);
            var response = new Response<List<GetQuestionAndAnswerByTypeResponse>>(result);

            return Task.FromResult(response);
        }
    }
}
