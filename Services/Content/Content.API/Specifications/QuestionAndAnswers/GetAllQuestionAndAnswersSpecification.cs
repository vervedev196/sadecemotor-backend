using Content.API.Data.Entities;
using Content.API.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.QuestionAndAnswers;

public sealed class GetAllQuestionAndAnswersSpecification : BaseSpecification<QuestionAndAnswer>
{
    public GetAllQuestionAndAnswersSpecification(bool? showOnHomepage)
    {
        // TODO: Module type should come from the request.
        Criteria = answer => answer.Status == QuestionAnswerStatusType.Active && answer.ModuleType == QuestionAnswerModuleType.ClassifiedAd;
        
        if (showOnHomepage == true)
        {
            Criteria = Criteria.And(answer => answer.ShowOnHomepage);
        }

        ApplyNoTrack(true);
        ApplyOrderBy(blogCategory => blogCategory.ListingOrder);
    }
}