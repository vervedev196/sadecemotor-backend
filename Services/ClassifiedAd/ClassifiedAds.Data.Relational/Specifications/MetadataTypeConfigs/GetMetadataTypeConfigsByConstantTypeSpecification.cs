using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataTypes;

public sealed class GetMetadataTypeConfigsByConstantTypeSpecification
    : BaseSpecification<MetadataTypeConfig>
{
    public GetMetadataTypeConfigsByConstantTypeSpecification(MetadataConstantType metadataConstantType, params string[] includes)
    {
        Criteria = config => config.ConstantType == metadataConstantType;

        ApplyNoTrack(true);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}