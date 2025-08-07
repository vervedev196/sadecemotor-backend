using Content.API.Enums;

namespace Content.API.Features.AgreementVersions.GetAllDocuments;

public class GetAllAgreementDocumentsResponse
{
    public Guid VersionId { get; set; }
    public Guid AgreementId { get; set; }
    public string Title { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int VersionNumber { get; set; }
    public AgreementStatusType Status { get; set; }
}