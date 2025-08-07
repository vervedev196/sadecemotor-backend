using MediatR;
using SadeceMotor.Shared.Models;

namespace Management.API.Features.Audits.GetAll;

public class GetAllAuditLogsRequest(string role, int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<GetAllAuditLogsResponse>>
{
    public string RoleName { get; set; } = role;
    public int PageIndex { get; set; } = pageIndex;
    public int PageSize { get; set; } = pageSize;
}