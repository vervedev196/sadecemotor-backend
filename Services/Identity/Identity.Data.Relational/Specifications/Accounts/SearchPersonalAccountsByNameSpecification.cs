using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace Identity.Data.Relational.Specifications.Accounts;

public class SearchPersonalAccountsByNameSpecification : BaseSpecification<Account>
{
    public SearchPersonalAccountsByNameSpecification(string searchTerm, AccountFilterOrderType filterOrderType, int pageIndex = 0, int pageSize = 10, params string[] includes)
    {
        Criteria = account => account.AccountType == AccountType.Personal;
        if (!string.IsNullOrEmpty(searchTerm))
        {
            Criteria = Criteria.And(account => EF.Functions.ILike(account.Email, $"%{searchTerm}%"));
        }

        ApplyPaging(pageIndex, pageSize);
        ApplyNoTrack(true);
        ApplyOrderBy(filterOrderType);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    private void ApplyOrderBy(AccountFilterOrderType filterOrderType)
    {
        switch (filterOrderType)
        {
            case AccountFilterOrderType.DateDesc:
                ApplyOrderByDescending(account => account.CreatedUtc);
                break;
            case AccountFilterOrderType.DateAsc:
                ApplyOrderBy(account => account.CreatedUtc);
                break;
            case AccountFilterOrderType.NameDesc:
                ApplyOrderByDescending(account => account.FirstName);
                break;
            case AccountFilterOrderType.NameAsc:
                ApplyOrderBy(account => account.FirstName);
                break;
            case AccountFilterOrderType.EmailDesc:
                ApplyOrderByDescending(account => account.Email);
                break;
            case AccountFilterOrderType.EmailAsc:
                ApplyOrderBy(account => account.Email);
                break;
            case AccountFilterOrderType.PhoneDesc:
                ApplyOrderByDescending(account => account.PhoneNumber);
                break;
            case AccountFilterOrderType.PhoneAsc:
                ApplyOrderBy(account => account.PhoneNumber);
                break;
            case AccountFilterOrderType.EmailConfirmedDesc:
                ApplyOrderByDescending(account => account.EmailConfirmed);
                break;
            case AccountFilterOrderType.EmailConfirmedAsc:
                ApplyOrderBy(account => account.EmailConfirmed);
                break;
            case AccountFilterOrderType.PhoneConfirmedDesc:
                ApplyOrderByDescending(account => account.PhoneNumberConfirmed);
                break;
            case AccountFilterOrderType.PhoneConfirmedAsc:
                ApplyOrderBy(account => account.PhoneNumberConfirmed);
                break;
        }
    }
}