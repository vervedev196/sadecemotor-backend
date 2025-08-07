using MediatR;
using Marketplace.Data.Relational.Enums;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.Create
{
    public class CreateOpportunityCategoryCampaignRequest : IRequest<Response<CreateOpportunityCategoryCampaignResponse>>
    {
        public Guid CategoryId { get; set; }
        public Guid CompanyId { get; set; }
        public string Title { get; set; }
        public IFormFile? Image { get; set; }
        public int? Order { get; set; }
        public string? Slug { get; set; }
        public string? Url { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get;  set; }
        public StatusType StatusType { get; set; }
        public bool ShowOnHomepage { get; set; }
        [JsonIgnore] internal string CreatedBy { get; set; }
    }
}
