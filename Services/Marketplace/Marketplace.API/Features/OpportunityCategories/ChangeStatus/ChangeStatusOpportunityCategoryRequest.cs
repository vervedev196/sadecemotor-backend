using Marketplace.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategories.ChangeStatus
{
    public class ChangeStatusOpportunityCategoryRequest : LoggableRequest, IRequest
    {
        public StatusType StatusType { get; set; }
        [JsonIgnore] internal string ModifiedBy { get; set; }
        [JsonIgnore] internal Guid OpportunityCategoryId { get; set; }
        public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
    }
}
