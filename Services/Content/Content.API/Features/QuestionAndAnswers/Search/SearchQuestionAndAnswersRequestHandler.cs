using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.QuestionAndAnswers;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.QuestionAndAnswers.Search;

public class SearchQuestionAndAnswersRequestHandler(IQuestionAndAnswerRepository questionAndAnswerRepository, IMapper mapper) : IRequestHandler<SearchQuestionAndAnswersRequest, PagedResponse<SearchQuestionAndAnswersResponse>>
{
    public Task<PagedResponse<SearchQuestionAndAnswersResponse>> Handle(SearchQuestionAndAnswersRequest request, CancellationToken cancellationToken)
    {
        var searchQuestionAndAnswerSpecification = new SearchQuestionAndAnswerSpecification(request.SearchTerm, request.Status, request.ModuleType, request.ListingOrder, request.PageIndex - 1, request.PageSize);
        var questionAndAnswers = questionAndAnswerRepository.GetAll(searchQuestionAndAnswerSpecification);
        var count = questionAndAnswerRepository.Count(searchQuestionAndAnswerSpecification);

        var result = mapper.Map<List<SearchQuestionAndAnswersResponse>>(questionAndAnswers);
        var response = new PagedResponse<SearchQuestionAndAnswersResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}