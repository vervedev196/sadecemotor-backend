using Content.API.Data.Entities;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.QuestionAndAnswers
{
    public class GetQuestionAndAnswerByTypeSpecification : BaseSpecification<QuestionAndAnswer>
    {
        public GetQuestionAndAnswerByTypeSpecification(QuestionAnswerModuleType moduleType)
        {
            Criteria = faq => faq.Status == QuestionAnswerStatusType.Active && faq.ModuleType == moduleType;

            ApplyNoTrack(true);
            ApplyOrderBy(faq => faq.ListingOrder);
        }
    }
}
