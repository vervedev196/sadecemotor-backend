using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.QuestionAndAnswers.GetById;

public class GetQuestionAndAnswerByIdRequest(Guid id) : IRequest<Response<GetQuestionAndAnswerByIdResponse>>
{
    public Guid Id { get; set; } = id;
}