using Content.API.Data.Entities;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Agreements;

public sealed class GetAgreementVersionByIdSpecification : BaseSpecification<AgreementVersion>
{
    public GetAgreementVersionByIdSpecification(Guid agreementVersionId, bool noTrack = false, params string[] includes)
    {
        Criteria = category => category.AgreementVersionId == agreementVersionId;

        ApplyNoTrack(noTrack);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public GetAgreementVersionByIdSpecification(AgreementType agreementType, bool noTrack = false, params string[] includes)
    {
        Criteria = aggrement => aggrement.Agreement.AgreementType == agreementType && aggrement.Status == AgreementStatusType.Active;

        ApplyNoTrack(noTrack);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}