using MediatR;
using Newtonsoft.Json;

namespace Identity.API.Features.CmsManagements.UpdateAllClaims
{
    public class UpdateAllClaimsRequest : IRequest
    {
        [JsonIgnore] public Guid UserId { get; set; }
    }
}
