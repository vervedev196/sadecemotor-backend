using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetClassifiedAdByCustomerIdSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdByCustomerIdSpecification(Guid customerId, params string[] includes)
    {
        Criteria = ad => ad.CustomerId == customerId;

        ApplyOrderByDescending(ad => ad.CreatedUtc);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public GetClassifiedAdByCustomerIdSpecification(Guid customerId, List<Guid> metadataTypes, bool isActive, ClassifiedAdFilterOrder orderBy, CategoryType? categoryType, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = ad => ad.CustomerId == customerId;

        if (isActive)
        {
            Criteria = Criteria.And(a => a.Status == ClassifiedAdStatusType.Active);
        }
        else
        {
            Criteria = Criteria.And(a => a.Status == ClassifiedAdStatusType.Passive
                                         || a.Status == ClassifiedAdStatusType.PendingReview
                                         || a.Status == ClassifiedAdStatusType.Rejected
                                         || a.Status == ClassifiedAdStatusType.Ended);
        }

        if (categoryType != null)
        {
            Criteria = Criteria.And(a => a.Category.CategoryType == categoryType.Value);
        }

        ApplyOrderByDescending(ad => ad.CreatedUtc);

        AddInclude(ad => ad.Metadata.Where(w => metadataTypes.Contains(w.MetadataTypeId.Value)));

        ApplyOrder(orderBy);

        ApplyPaging(pageIndex, pageSize);

        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    private void ApplyOrder(ClassifiedAdFilterOrder orderBy)
    {
        switch (orderBy)
        {
            case ClassifiedAdFilterOrder.DateDesc:
                ApplyOrderByDescending(o => o.CreatedUtc);
                break;
            case ClassifiedAdFilterOrder.DateAsc:
                ApplyOrderBy(o => o.CreatedUtc);
                break;
            case ClassifiedAdFilterOrder.PriceDesc:
                ApplyOrderByDescending(o => o.Price.Amount);
                break;
            case ClassifiedAdFilterOrder.PriceAsc:
                ApplyOrderBy(o => o.Price.Amount);
                break;
            case ClassifiedAdFilterOrder.KilometerDesc:
                ApplyOrderByDescending(o => Convert.ToInt32(o.Metadata.FirstOrDefault(w => w.Type.MetadataTypeConfig.ConstantType == MetadataConstantType.Kilometer).Text));
                break;
            case ClassifiedAdFilterOrder.KilometerAsc:
                ApplyOrderBy(o => Convert.ToInt32(o.Metadata.FirstOrDefault(w => w.Type.MetadataTypeConfig.ConstantType == MetadataConstantType.Kilometer).Text));
                break;
            case ClassifiedAdFilterOrder.YearDesc:
                ApplyOrderByDescending(o => Convert.ToInt32(o.Metadata.FirstOrDefault(w => w.Type.MetadataTypeConfig.ConstantType == MetadataConstantType.Year).Text));
                break;
            case ClassifiedAdFilterOrder.YearAsc:
                ApplyOrderBy(o => Convert.ToInt32(o.Metadata.FirstOrDefault(w => w.Type.MetadataTypeConfig.ConstantType == MetadataConstantType.Year).Text));
                break;
            default:
                ApplyOrderByDescending(o => o.ApprovedAt);
                break;
                break;
        }
    }

    public GetClassifiedAdByCustomerIdSpecification(Guid customerId, ClassifiedAdStatusType status, params string[] includes)
    {
        Criteria = ad => ad.CustomerId == customerId &&
                         ad.Status == status;

        ApplyOrderByDescending(ad => ad.CreatedUtc);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }


    public GetClassifiedAdByCustomerIdSpecification(Guid customerId, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = ad => ad.CustomerId == customerId;

        ApplyOrderByDescending(ad => ad.CreatedUtc);
        ApplyPaging(pageIndex, pageSize);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}