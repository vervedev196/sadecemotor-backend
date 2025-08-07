using LinqKit;
using Microsoft.EntityFrameworkCore;
using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Specifications.Companies;

public class CheckCompanyIfExistByNameSpecification : BaseSpecification<Company>
{
    public CheckCompanyIfExistByNameSpecification(string name, params string[] includes)
    {
        Criteria = company => EF.Functions.ILike(company.Name, name);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public CheckCompanyIfExistByNameSpecification(Guid companyId, string name, params string[] includes)
    {
        Criteria = company => company.CompanyId != companyId && EF.Functions.ILike(company.Name, name);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}