using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetClassifiedAdByIdSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdByIdSpecification(Guid classifiedAdId, Guid accountId, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAdId == classifiedAdId && ad.CustomerId == accountId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetClassifiedAdByIdSpecification(Guid classifiedAdId, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAdId == classifiedAdId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetClassifiedAdByIdSpecification(List<Guid> classifiedAdIds, List<Guid> metadataTypes,  params string[] includes)
    {
        Criteria = ad => classifiedAdIds.Contains(ad.ClassifiedAdId);

        AddInclude(ad => ad.Metadata.Where(w => metadataTypes.Contains(w.MetadataTypeId.Value)));
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetClassifiedAdByIdSpecification(Guid classifiedAdId, bool isPreview, params string[] includes)
    {
        Criteria = ad => ad.ClassifiedAdId == classifiedAdId;

        if (isPreview)
        {
            Criteria = Criteria.And(ad => ad.Status != ClassifiedAdStatusType.Deleted && 
                                          ad.Status != ClassifiedAdStatusType.DeletedDraft);
        }

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}

public sealed class GetClassifiedAdByBrandIdAndStatusSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdByBrandIdAndStatusSpecification(Guid brandId, ClassifiedAdStatusType? status, params string[] includes)
    {
        Criteria = ad => ad.BrandId == brandId;
        
        if(status != null) Criteria = Criteria.And(ad => ad.Status == status);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}

public sealed class GetClassifiedAdByCategoryIdAndStatusSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdByCategoryIdAndStatusSpecification(Guid categoryId, ClassifiedAdStatusType? status, params string[] includes)
    {
        Criteria = ad => ad.CategoryId == categoryId;
        
        if(status != null) Criteria = Criteria.And(ad => ad.Status == status);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}

public sealed class GetClassifiedAdByBrandModelIdAndStatusSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdByBrandModelIdAndStatusSpecification(Guid brandModelId, ClassifiedAdStatusType? status, params string[] includes)
    {
        Criteria = ad => ad.BrandModelId == brandModelId;
        
        if(status != null) Criteria = Criteria.And(ad => ad.Status == status);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}

public sealed class GetClassifiedAdByCityIdAndStatusSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdByCityIdAndStatusSpecification(Guid cityId, ClassifiedAdStatusType? status, params string[] includes)
    {
        Criteria = ad => ad.CityId == cityId;
        
        if(status != null) Criteria = Criteria.And(ad => ad.Status == status);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}

public sealed class GetClassifiedAdByTownIdAndStatusSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdByTownIdAndStatusSpecification(Guid townId, ClassifiedAdStatusType? status, params string[] includes)
    {
        Criteria = ad => ad.TownId == townId;
        
        if(status != null) Criteria = Criteria.And(ad => ad.Status == status);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}