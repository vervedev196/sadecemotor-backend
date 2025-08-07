using AutoMapper;
using Management.API.Constants;
using Management.API.Exceptions;
using Management.Data.ElasticSearch.Interfaces;
using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;

namespace Management.API.Features.Audits.GetAll;

public class GetAllAuditLogsRequestHandler(IElasticAuditLogRepository elasticAuditLogRepository, IMapper mapper) : IRequestHandler<GetAllAuditLogsRequest, PagedResponse<GetAllAuditLogsResponse>>
{
    public async Task<PagedResponse<GetAllAuditLogsResponse>> Handle(GetAllAuditLogsRequest request, CancellationToken cancellationToken)
    {
        if (!request.RoleName.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }
        var pageIndex = request.PageIndex - 1;
        var auditLogsResponse = await elasticAuditLogRepository.GetAuditLogs(pageIndex, request.PageSize, cancellationToken);
        var auditLogs = auditLogsResponse.Documents;
        var count = (int)auditLogsResponse.Total;

        var result = mapper.Map<List<GetAllAuditLogsResponse>>(auditLogs);
        var response = new PagedResponse<GetAllAuditLogsResponse>(result, count, request.PageIndex, request.PageSize);

        return response;
    }
}