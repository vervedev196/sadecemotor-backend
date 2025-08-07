using MediatR;
using Marketplace.Data.Relational.Enums;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.GetAll
{
    public class
        GetAllOpportunityCategoryCampaignsRequest : IRequest<PagedResponse<GetAllOpportunityCategoryCampaignsResponse>>
    {
        public string? SearchTerm { get; set; }
        public Guid? CompanyId { get; set; }
        public Guid? OpportunityCategoryId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public StatusType? StatusType { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }
}