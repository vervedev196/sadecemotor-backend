using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.QuestionAndAnswers.GetAll;

public class GetAllQuestionAndAnswersRequest() : IRequest<Response<List<GetAllQuestionAndAnswersResponse>>>
{
    public bool? ShowOnHomepage { get; set; } = false;
}