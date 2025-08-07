using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdEdits;

public sealed class GetClassifiedAdEditByClassifiedAdIdSpecification : BaseSpecification<ClassifiedAdEdit>
{
    public GetClassifiedAdEditByClassifiedAdIdSpecification(Guid classifiedAdId, params string[] includes)
    {
        Criteria = edit => edit.ClassifiedAdId == classifiedAdId &&
                           edit.ChangeStatusType == ClassifiedAdChangeStatusType.WaitingForReview;

        ApplyOrderBy(edit => edit.CreatedUtc);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public GetClassifiedAdEditByClassifiedAdIdSpecification(Guid classifiedAdId, ClassifiedAdChangeStatusType statusType, params string[] includes)
    {
        Criteria = edit => edit.ClassifiedAdId == classifiedAdId &&
                           edit.ChangeStatusType == statusType;

        ApplyOrderBy(edit => edit.CreatedUtc);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}