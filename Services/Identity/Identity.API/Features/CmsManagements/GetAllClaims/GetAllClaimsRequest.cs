using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.CmsManagements.GetAllClaims
{
    public class GetAllClaimsRequest : IRequest<Response<List<GetAllClaimsResponse>>>
    {
        public Guid RoleId { get; set; }
        [JsonIgnore]
        public Guid UserId { get; set; }
    }
}
