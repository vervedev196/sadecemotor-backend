using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.QuestionAndAnswers;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.QuestionAndAnswers.GetById;

public class GetQuestionAndAnswerByIdRequestHandler(IQuestionAndAnswerRepository questionAndAnswerRepository, IMapper mapper):IRequestHandler<GetQuestionAndAnswerByIdRequest, Response<GetQuestionAndAnswerByIdResponse>>
{
    public Task<Response<GetQuestionAndAnswerByIdResponse>> Handle(GetQuestionAndAnswerByIdRequest request, CancellationToken cancellationToken)
    {
        var questionAnswerSpecification = new GetQuestionAndAnswerByIdSpecification(request.Id);
        var questionAnswer = questionAndAnswerRepository.Get(questionAnswerSpecification);
        
        if (questionAnswer == null)
        {
            throw new QuestionAndAnswerNotFoundException(ErrorMessages.QuestionAndAnswerNotFound);
        }
        
        var result = mapper.Map<GetQuestionAndAnswerByIdResponse>(questionAnswer);
        var response = new Response<GetQuestionAndAnswerByIdResponse>(result);

        return Task.FromResult(response);
    }
}