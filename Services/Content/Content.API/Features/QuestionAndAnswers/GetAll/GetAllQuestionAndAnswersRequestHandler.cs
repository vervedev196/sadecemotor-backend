using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.BlogCategories;
using Content.API.Specifications.QuestionAndAnswers;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.QuestionAndAnswers.GetAll;

public class GetAllQuestionAndAnswersRequestHandler(IQuestionAndAnswerRepository questionAndAnswerRepository, IMapper mapper) : IRequestHandler<GetAllQuestionAndAnswersRequest, Response<List<GetAllQuestionAndAnswersResponse>>>
{
    public Task<Response<List<GetAllQuestionAndAnswersResponse>>> Handle(GetAllQuestionAndAnswersRequest request, CancellationToken cancellationToken)
    {
        var brandModelsSpecification = new GetAllQuestionAndAnswersSpecification(request.ShowOnHomepage);
        var brandModels = questionAndAnswerRepository.GetAll(brandModelsSpecification);

        var result = mapper.Map<List<GetAllQuestionAndAnswersResponse>>(brandModels);
        var response = new Response<List<GetAllQuestionAndAnswersResponse>>(result);

        return Task.FromResult(response);
    }
}