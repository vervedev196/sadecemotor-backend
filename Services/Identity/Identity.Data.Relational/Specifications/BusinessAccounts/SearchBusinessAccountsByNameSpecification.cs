using Identity.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.BusinessAccounts;

public class SearchBusinessAccountsByNameSpecification : BaseSpecification<BusinessAccount>
{
    public SearchBusinessAccountsByNameSpecification(string searchTerm, int pageIndex = 0, int pageSize = 10, params string[] includes)
    {
        Criteria = businessAccount => EF.Functions.ILike(businessAccount.Name, $"%{searchTerm}%")
                                      | EF.Functions.ILike(businessAccount.CommercialTitle, $"%{searchTerm}%")
                                      | EF.Functions.ILike(businessAccount.Account.FirstName, $"%{searchTerm}%")
                                      | EF.Functions.ILike(businessAccount.Account.LastName, $"%{searchTerm}%");


        ApplyPaging(pageIndex, pageSize);
        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}