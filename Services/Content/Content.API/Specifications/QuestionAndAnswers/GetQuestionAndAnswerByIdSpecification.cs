using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.QuestionAndAnswers;

public sealed class GetQuestionAndAnswerByIdSpecification: BaseSpecification<QuestionAndAnswer>
{
    public GetQuestionAndAnswerByIdSpecification(Guid questionAndAnswerId)
    {
        Criteria = qa => qa.QuestionAndAnswerId == questionAndAnswerId;
    }
}