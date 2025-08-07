using Content.API.Enums;

namespace Content.API.Features.AgreementVersions.GetLastVersionByType;

public class GetLastVersionByTypeAgreementVersionResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Content { get; protected set; }
    public AgreementType AgreementType { get; set; }
    public Guid AgreementId { get; protected set; }
    public int VersionNumber { get; protected set; }
}