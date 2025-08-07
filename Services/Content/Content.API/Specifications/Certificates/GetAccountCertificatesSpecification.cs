using Content.API.Data.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Certificates;

public class GetAccountCertificatesSpecification : BaseSpecification<Certificate>
{
    public GetAccountCertificatesSpecification(Guid accountId, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Certificate>(true);
        Criteria = Criteria.And(c => c.AccountId == accountId && c.CertificateDate <= DateTime.UtcNow);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}