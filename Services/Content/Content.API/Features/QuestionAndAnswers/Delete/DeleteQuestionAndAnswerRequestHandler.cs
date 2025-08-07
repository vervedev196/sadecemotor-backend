using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.QuestionAndAnswers;
using MediatR;

namespace Content.API.Features.QuestionAndAnswers.Delete;

public class DeleteQuestionAndAnswerRequestHandler(IQuestionAndAnswerRepository questionAndAnswerRepository) : IRequestHandler<DeleteQuestionAndAnswerRequest>
{
    public async Task Handle(DeleteQuestionAndAnswerRequest request, CancellationToken cancellationToken)
    {
        var qaSpesification = new GetQuestionAndAnswerByIdSpecification(request.Id);
        var questionAndAnswer = questionAndAnswerRepository.Get(qaSpesification);

        if (questionAndAnswer == null)
        {
            throw new QuestionAndAnswerNotFoundException(ErrorMessages.QuestionAndAnswerNotFound);
        }

        questionAndAnswer.Delete(request.DeletedBy);
        questionAndAnswerRepository.Update(questionAndAnswer);
        await questionAndAnswerRepository.SaveAsync(cancellationToken);
    }
}