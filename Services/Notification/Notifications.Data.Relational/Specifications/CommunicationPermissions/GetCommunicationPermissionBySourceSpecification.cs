using Notifications.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace Notifications.Data.Relational.Specifications.CommunicationPermissions;

public class GetCommunicationPermissionBySourceSpecification : BaseSpecification<CommunicationPermission>
{
    public GetCommunicationPermissionBySourceSpecification(CommunicationPermissionSourceType sourceType, Guid sourceId )
    {
        Criteria = x => x.Source == sourceType && x.SourceId == sourceId; 
    }
}