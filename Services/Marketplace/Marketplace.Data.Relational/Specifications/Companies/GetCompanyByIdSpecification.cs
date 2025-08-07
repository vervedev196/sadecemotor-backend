using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Specifications.Companies;

public class GetCompanyByIdSpecification : BaseSpecification<Company>
{
    public GetCompanyByIdSpecification(Guid companyId, params string[] includes)
    {
        Criteria = company => company.CompanyId == companyId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}