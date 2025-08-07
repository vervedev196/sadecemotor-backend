using Content.API.Data.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Agreements;

public sealed class GetAllAgreementsSpecification : BaseSpecification<Agreement>
{
    public GetAllAgreementsSpecification()
    {
        Criteria = PredicateBuilder.New<Agreement>(true);

        ApplyNoTrack(true);
        ApplyOrderBy(agreement => agreement.Title);
    }
}