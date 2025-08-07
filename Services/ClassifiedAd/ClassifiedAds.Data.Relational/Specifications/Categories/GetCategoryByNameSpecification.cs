using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Categories;

public sealed class GetCategoryByNameSpecification : BaseSpecification<Category>
{
    public GetCategoryByNameSpecification(string name, Guid? parentCategoryId, params string[] includes)
    {
        if (parentCategoryId != null)
        {
            Criteria = category => category.Name == name && category.ParentCategoryId == parentCategoryId;
        }
        else
        {
            Criteria = category => category.Name == name;
        }

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}