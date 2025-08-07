using Content.API.Data.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Certificates;

public class GetAllCertificatesSpecification : BaseSpecification<Certificate>
{
    public GetAllCertificatesSpecification(int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Certificate>(true);
        Criteria = Criteria.And(w => w.CertificateDate <= DateTime.UtcNow);

        ApplyPaging(pageIndex, pageSize);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}