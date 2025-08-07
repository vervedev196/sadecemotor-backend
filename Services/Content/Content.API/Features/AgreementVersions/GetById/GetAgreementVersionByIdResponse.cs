using Content.API.Enums;

namespace Content.API.Features.AgreementVersions.GetById;

public class GetAgreementVersionByIdResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public AgreementStatusType Status { get; set; }
    public int VersionNumber { get; set; }
    public AgreementType AgreementType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}