using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.QuestionAndAnswers.GetByType;

public class GetQuestionAndAnswerByTypeRequest(QuestionAnswerModuleType moduleType) : IRequest<Response<List<GetQuestionAndAnswerByTypeResponse>>>
{
    public QuestionAnswerModuleType ModuleType { get; set; } = moduleType;
}
