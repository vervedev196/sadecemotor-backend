using Content.API.Enums;

namespace Content.API.Features.AgreementVersions.GetAll;

public class GetAllAgreementVersionsResponse
{
    public Guid Id { get; set; }
    public bool IsActive { get; protected set; }
    public int VersionNumber { get; protected set; }
}