using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAdMedias;

public sealed class GetClassifiedAdMediaByIdSpecification : BaseSpecification<ClassifiedAdMedia>
{
    public GetClassifiedAdMediaByIdSpecification(Guid classifiedAdMediaId, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAdMediaId == classifiedAdMediaId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}