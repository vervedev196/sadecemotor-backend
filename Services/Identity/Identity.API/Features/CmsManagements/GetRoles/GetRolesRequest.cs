using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.CmsManagements.GetRoles
{
    public class GetRolesRequest : IRequest<Response<List<GetRolesResponse>>>
    {
        public Guid? AccountId { get; set; }
        [JsonIgnore]
        public Guid UserId { get; set; }
    }
}
