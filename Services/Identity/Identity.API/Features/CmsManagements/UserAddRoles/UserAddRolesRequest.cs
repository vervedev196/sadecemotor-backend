using MediatR;

namespace Identity.API.Features.CmsManagements.UserAddRoles
{
    public class UserAddRolesRequest : IRequest
    {
        public Guid UserId { get; set; }
        public List<Guid> Roles { get; set; }
    }
}
