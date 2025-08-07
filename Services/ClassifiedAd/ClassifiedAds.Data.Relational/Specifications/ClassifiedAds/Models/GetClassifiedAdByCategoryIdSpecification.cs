using SadeceMotor.Shared.EntityFramework.Abstractions;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds.Models;

public class GetClassifiedAdByCategoryIdSpecification: BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdByCategoryIdSpecification(Guid categoryId, params string[] includes)
    {
        Criteria = ad => ad.CategoryId == categoryId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}

