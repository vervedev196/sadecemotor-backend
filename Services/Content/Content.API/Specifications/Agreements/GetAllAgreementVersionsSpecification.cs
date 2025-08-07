using Content.API.Data.Entities;
using Content.API.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Agreements;

public sealed class GetAllAgreementVersionsSpecification : BaseSpecification<AgreementVersion>
{
    public GetAllAgreementVersionsSpecification(AgreementStatusType? status, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<AgreementVersion>(true);

        if (status.HasValue)
        {
            Criteria = Criteria.And(version => version.Status == status.Value);
        }

        ApplyPaging(pageIndex, pageSize);
        ApplyOrderByDescending(version => version.ModifiedUtc ?? version.CreatedUtc);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}