using Management.API.Constants;
using Management.API.Exceptions;
using Management.Data.ElasticSearch.Entities;
using Management.Data.ElasticSearch.Interfaces;
using MediatR;
using SadeceMotor.Shared.Constants;

namespace Management.API.Features.Audits.Create;

public class CreateAuditLogRequestHandler(IElasticAuditLogRepository elasticAuditLogRepository) : IRequestHandler<CreateAuditLogRequest>
{
    public Task Handle(CreateAuditLogRequest request, CancellationToken cancellationToken)
    {
        if (!request.RoleName.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }
        
        var log = new AuditLog
        {
            Id = Guid.NewGuid(),
            AccountId = request.AccountId,
            Action = request.Action,
            Description = request.Description,
            Email = request.Email,
            FullName = request.FullName,
            CreatedUtc = request.CreatedUtc
        };
        elasticAuditLogRepository.Create(log);
        return Task.CompletedTask;
    }
}