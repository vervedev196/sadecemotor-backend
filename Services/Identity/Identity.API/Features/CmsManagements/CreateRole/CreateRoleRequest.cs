using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.CmsManagements.CreateRole
{
    public class CreateRoleRequest : IRequest<Response<CreateRoleResponse>>
    {
        public string Name { get; set; }
        [JsonIgnore] public Guid UserId { get; set; }
    }
}
