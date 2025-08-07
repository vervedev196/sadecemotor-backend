using Content.API.Data.Entities;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Agreements;

public sealed class GetAgreementByAgreementTypeSpecification : BaseSpecification<Agreement>
{
    public GetAgreementByAgreementTypeSpecification(AgreementType agreementType, params string[] includes)
    {
        Criteria = agreement => agreement.AgreementType == agreementType;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}