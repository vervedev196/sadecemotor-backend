using AutoMapper;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.QuestionAndAnswers.Create;

public class CreateQuestionAndAnswerRequestHandler(IQuestionAndAnswerRepository questionAndAnswerRepository, IMapper mapper)
    : IRequestHandler<CreateQuestionAndAnswerRequest, Response<CreateQuestionAndAnswerResponse>>
{
    public async Task<Response<CreateQuestionAndAnswerResponse>> Handle(CreateQuestionAndAnswerRequest request,
        CancellationToken cancellationToken)
    {
        // TODO: should be removed
        var moduleType = request.ModuleType == Enums.QuestionAnswerModuleType.Motopark ? QuestionAnswerModuleType.Marketplace : request.ModuleType;

        var qaModel = new QuestionAndAnswer(request.Question, request.Answer, request.ListingOrder, request.Status, request.ShowOnHomepage, moduleType, request.CreatedBy);
        questionAndAnswerRepository.Add(qaModel);
        await questionAndAnswerRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateQuestionAndAnswerResponse>(qaModel);
        var response = new Response<CreateQuestionAndAnswerResponse>(result);

        return response;
    }
}