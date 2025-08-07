using MediatR;

namespace Content.API.Features.QuestionAndAnswers.Delete;

public class DeleteQuestionAndAnswerRequest(Guid questionAndAnswerId, string deletedBy) : IRequest
{
    public Guid Id { get; } = questionAndAnswerId;
    public string DeletedBy { get; set; } = deletedBy;
}