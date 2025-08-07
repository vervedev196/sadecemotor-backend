using Notifications.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Notifications.Data.Relational.Specifications.CommunicationPermissions;

public class GetCommunicationPermissionSpecification : BaseSpecification<CommunicationPermission>
{
    public GetCommunicationPermissionSpecification(bool isSent = false)
    {
        Criteria = x => x.IsSent == isSent &&  x.DeletedUtc == null;
    }
}