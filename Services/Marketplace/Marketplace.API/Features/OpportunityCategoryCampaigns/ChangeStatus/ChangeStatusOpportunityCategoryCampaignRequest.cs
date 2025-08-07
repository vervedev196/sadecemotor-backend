using Marketplace.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.ChangeStatus
{
    public class ChangeStatusOpportunityCategoryCampaignRequest : LoggableRequest, IRequest
    {
        public StatusType StatusType { get; set; }
        [JsonIgnore]
        internal Guid Id { get; set; }
        [JsonIgnore] internal string ModifiedBy { get; set; }
        public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
    }
}
