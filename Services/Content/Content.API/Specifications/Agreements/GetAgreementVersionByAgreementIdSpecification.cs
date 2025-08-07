using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Agreements;

public sealed class GetAgreementVersionByAgreementIdSpecification: BaseSpecification<AgreementVersion>
{
    public GetAgreementVersionByAgreementIdSpecification(Guid agreementId)
    {
        Criteria = category => category.AgreementId == agreementId;
    }
}