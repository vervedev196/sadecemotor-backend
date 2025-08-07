using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;

public sealed class GetAllClassifiedAdsSpecification : BaseSpecification<ClassifiedAd>
{
    public GetAllClassifiedAdsSpecification()
    {
        Criteria = ad => ad.Status == ClassifiedAdStatusType.Active;
    }
}

public sealed class GetClassifiedAdBySearchTermSpecification : BaseSpecification<ClassifiedAd>
{
    public GetClassifiedAdBySearchTermSpecification(string searchTerm,
        params string[] includes)
    {
        int.TryParse(searchTerm, out var number);
        Criteria = ad => (EF.Functions.ILike(ad.Title, $"%{searchTerm}%")
                          || EF.Functions.ILike(ad.Description, $"%{searchTerm}%"));


        if (number > 0)
            Criteria = Criteria.Or(ad => ad.ClassifiedAdNumber == number);

        Criteria = Criteria.And(ad => ad.Status == ClassifiedAdStatusType.Active);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}