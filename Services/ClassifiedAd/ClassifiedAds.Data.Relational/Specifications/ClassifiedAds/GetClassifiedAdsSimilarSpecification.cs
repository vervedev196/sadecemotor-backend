using System.Linq.Expressions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetClassifiedAdsSimilarSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdsSimilarSpecification(Guid? brandId, Guid? brandModelId, Guid? vehicleTypeId,
        List<Guid> showInListMetadataTypeIds, params string[] includes)
    {
        Criteria = ad => ad.Status == ClassifiedAdStatusType.Active;

        Expression<Func<ClassifiedAd, bool>> conditions = PredicateBuilder.New<ClassifiedAd>(false);
        if (brandId != null)
        {
            conditions = conditions.Or(o => o.BrandId == brandId.Value);
        }
        if (brandModelId != null)
        {
            conditions = conditions.Or(o => o.BrandModelId == brandModelId.Value);
        }
        if (vehicleTypeId != null)
        {
            conditions = conditions.Or(o => o.BrandModel != null && o.BrandModel.VehicleTypeId == vehicleTypeId.Value);
        }

        Criteria = Criteria.And(conditions);
        
        ApplyPaging(0, 10);

        AddInclude(ad => ad.Metadata.Where(w => showInListMetadataTypeIds.Contains(w.MetadataTypeId.Value)));
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}