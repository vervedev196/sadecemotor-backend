using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Brands;

public sealed class GetBrandsSearchByNameSpecification : BaseSpecification<Brand>
{
    public GetBrandsSearchByNameSpecification(string word, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = brand => EF.Functions.ILike(brand.Name, $"%{word}%");
        ApplyPaging(pageIndex, pageSize);
        ApplyOrderBy(brand => brand.Name);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}