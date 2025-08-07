using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace Marketplace.API.Features.OpportunityCategories.Delete
{
    public class DeleteOpportunityCategoryRequest(Guid opportunityCategoryId, string deletedBy) : LoggableRequest, IRequest
    {
        public Guid OpportunityCategoryId { get; } = opportunityCategoryId;
        [JsonIgnore] internal string DeletedBy { get; } = deletedBy;
    }
}
