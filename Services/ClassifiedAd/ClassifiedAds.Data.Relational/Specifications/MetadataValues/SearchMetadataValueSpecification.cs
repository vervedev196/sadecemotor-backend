using ClassifiedAds.Data.Relational.Entities;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataValues;

public sealed class SearchMetadataValueSpecification : BaseSpecification<MetadataValue>
{
    public SearchMetadataValueSpecification(Guid metadataTypeId, string? value, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = metadataValue => metadataValue.MetadataTypeId == metadataTypeId;
        
        if (!string.IsNullOrEmpty(value))
        {
            Criteria = Criteria.And(m => EF.Functions.ILike(m.Value, $"%{value}%"));
        }
        
        ApplyPaging(pageIndex, pageSize);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}