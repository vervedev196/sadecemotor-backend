using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataTypes;

public sealed class GetMetadataTypeByIdSpecification : BaseSpecification<MetadataType>
{
    public GetMetadataTypeByIdSpecification(Guid metadataTypeId, params string[] includes)
    {
        Criteria = type => type.MetadataTypeId == metadataTypeId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    public GetMetadataTypeByIdSpecification(List<Guid> metadataTypeIds, params string[] includes)
    {
        Criteria = type => metadataTypeIds.Contains(type.MetadataTypeId);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}

public sealed class GetAllMetadataTypesSpecification : BaseSpecification<MetadataType>
{
    public GetAllMetadataTypesSpecification(Guid? categoryId, string searchTerm, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<MetadataType>(true);
        
        if (categoryId.HasValue)
        {
            Criteria = Criteria.And(type => type.CategoryId == categoryId);
        }
        
        if (!string.IsNullOrEmpty(searchTerm))
        {
            Criteria = Criteria.And(type => type.Name.Contains(searchTerm));
        }

        ApplyOrderBy(o => o.Name);
        ApplyPaging(pageIndex, pageSize);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}