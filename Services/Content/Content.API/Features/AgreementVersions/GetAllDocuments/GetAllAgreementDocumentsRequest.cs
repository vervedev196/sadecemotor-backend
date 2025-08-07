using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AgreementVersions.GetAllDocuments;

public class GetAllAgreementDocumentsRequest(AgreementStatusType? status, int pageIndex, int pageSize) : IRequest<PagedResponse<GetAllAgreementDocumentsResponse>>
{
    public AgreementStatusType? Status { get; set; } = status;
    public int PageIndex { get; set; } = pageIndex;
    public int PageSize { get; set; } = pageSize;
}