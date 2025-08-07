using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.MetadataValues;

public sealed class GetMetadataValuesByMetadataConstantTypeSpecification : BaseSpecification<MetadataValue>
{
    public GetMetadataValuesByMetadataConstantTypeSpecification(MetadataConstantType metadataConstantType, params string[] includes)
    {
        Criteria = metadataValue => metadataValue.MetadataType.MetadataTypeConfig.ConstantType == metadataConstantType;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}