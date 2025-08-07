using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Metadatas;

public sealed class GetMetadataByClassifiedAdIdSpecification : BaseSpecification<Metadata>
{
    public GetMetadataByClassifiedAdIdSpecification(Guid classifiedAdId, params string[] includes)
    {
        Criteria = metadata => metadata.ClassifiedAdId == classifiedAdId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetMetadataByClassifiedAdIdSpecification(Guid classifiedAdId, List<Guid> metadataTypes, params string[] includes)
    {
        Criteria = metadata => metadata.ClassifiedAdId == classifiedAdId && 
                               metadataTypes.Contains(metadata.MetadataTypeId.Value);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}