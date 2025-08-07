using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.CmsManagements.CreateClaims
{
    public class CreateClaimsRequest : IRequest<Response<CreateClaimsResponse>>
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }

        [JsonIgnore] public Guid UserId { get; set; }
    }
}
