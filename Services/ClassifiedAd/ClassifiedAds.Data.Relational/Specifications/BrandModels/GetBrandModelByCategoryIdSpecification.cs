using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.BrandModels;

public sealed class GetBrandModelByCategoryIdSpecification : BaseSpecification<BrandModel>
{
    public GetBrandModelByCategoryIdSpecification(CategoryType categoryType, params string[] includes)
    {
        Criteria = model => model.Brand.Category.CategoryType == categoryType;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}