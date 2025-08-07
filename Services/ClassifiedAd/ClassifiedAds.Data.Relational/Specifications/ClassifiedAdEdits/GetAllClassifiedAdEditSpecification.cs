using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdEdits;

public sealed class GetAllClassifiedAdEditSpecification : BaseSpecification<ClassifiedAdEdit>
{
    public GetAllClassifiedAdEditSpecification(Guid? accountId, ClassifiedAdChangeStatusType statusType, int pageIndex = 0, int pageSize = 10, params string[] includes)
    {
        Criteria = edit => edit.ChangeStatusType == statusType;
        
        if (accountId.HasValue)
        {
            Criteria = Criteria.And(e => e.ClassifiedAd.CustomerId == accountId);
        }
        
        ApplyOrderByDescending(p => p.CreatedUtc);
        ApplyPaging(pageIndex, pageSize);
        ApplyNoTrack(true);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}