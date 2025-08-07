using Notifications.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Specifications.CommunicationPermissions;

public class GetCommunicationPermissionByIdSpecification : BaseSpecification<CommunicationPermission>
{
    public GetCommunicationPermissionByIdSpecification(Guid id)
    {
        Criteria = x => x.CommunicationPermissionId == id; 
    }
}