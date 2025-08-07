using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Exceptions;
using Content.API.Specifications.BlogCategories;
using Content.API.Specifications.QuestionAndAnswers;
using MediatR;

namespace Content.API.Features.QuestionAndAnswers.Update;

public class UpdateQuestionAndAnswerRequestHandler(IQuestionAndAnswerRepository questionAndAnswerRepository) : IRequestHandler<UpdateQuestionAndAnswerRequest>
{
    public async Task Handle(UpdateQuestionAndAnswerRequest request, CancellationToken cancellationToken)
    {
        // TODO: should be removed
        var moduleType = request.ModuleType == Enums.QuestionAnswerModuleType.Motopark ? QuestionAnswerModuleType.Marketplace : request.ModuleType;

        var questionAndAnswerModelSpecification = new GetQuestionAndAnswerByIdSpecification(request.QuestionAndAnswerId);
        var questionAndAnswerModel = questionAndAnswerRepository.Get(questionAndAnswerModelSpecification);

        if (questionAndAnswerModel == null)
        {
            throw new QuestionAndAnswerNotFoundException(ErrorMessages.BlogCategoryNotFound);
        }

        questionAndAnswerModel.Update(request.Question, request.Answer, request.ListingOrder, request.Status, request.ShowOnHomepage, request.ModuleType, request.ModifiedBy);
        questionAndAnswerRepository.Update(questionAndAnswerModel);
        await questionAndAnswerRepository.SaveAsync(cancellationToken);
    }
}