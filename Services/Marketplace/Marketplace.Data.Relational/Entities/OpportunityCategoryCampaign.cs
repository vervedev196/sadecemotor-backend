using Marketplace.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Marketplace.Data.Relational.Entities
{
    public class OpportunityCategoryCampaign : Entity
    {
        public Guid OpportunityCategoryCampaignId { get; protected set; }
        public Guid OpportunityCategoryId { get; protected set; }
        public Guid CompanyId { get; protected set; }
        public string Title { get; protected set; }
        public string? ImageUrl { get; protected set; }
        public int? Order { get; protected set; }
        public string? Slug { get; protected set; }
        public string? Url { get; protected set; }
        public DateTime? StartDate { get; protected set; }
        public DateTime? EndDate { get; protected set; }
        public StatusType StatusType { get; protected set; }
        public bool ShowOnHomepage { get; protected set; }

        public virtual OpportunityCategory OpportunityCategory { get; protected set; }
        public virtual Company Company { get; protected set; }

        private OpportunityCategoryCampaign()
        {
        }

        public OpportunityCategoryCampaign(string title, string? imageUrl, int? order, string? slug, string? url, StatusType statusType, bool showOnHomepage,
                                           Guid opportunityCategoryId, Guid companyId, DateTime? startDate, DateTime? endDate, string createdBy)
        {
            OpportunityCategoryCampaignId = Guid.NewGuid();
            Title = title;
            ImageUrl = imageUrl;
            Order = order;
            Slug = slug;
            Url = url;
            OpportunityCategoryId = opportunityCategoryId;
            CompanyId = companyId;
            StatusType = statusType;
            StartDate = startDate;
            EndDate = endDate;
            ShowOnHomepage = showOnHomepage;

            CreatedBy = createdBy;
            CreatedUtc = DateTime.UtcNow;
        }

        public void Update(string title, string? imageUrl, int? order, string? slug, string? url, StatusType statusType, bool showOnHomepage,
                           Guid opportunityCategoryId, Guid companyId, DateTime? startDate, DateTime? endDate, string modifiedBy)
        {
            Title = title;
            ImageUrl = imageUrl;
            Order = order;
            Slug = slug;
            Url = url;
            StatusType = statusType;
            ShowOnHomepage = showOnHomepage;
            OpportunityCategoryId = opportunityCategoryId;
            CompanyId = companyId;
            StartDate = startDate;
            EndDate = endDate;

            ModifiedBy = modifiedBy;
            ModifiedUtc = DateTime.UtcNow;
        }

        public void Delete(string deletedBy)
        {
            DeletedBy = deletedBy;
            DeletedUtc = DateTime.UtcNow;
        }

        public void UpdateStatusType(StatusType statusType, string modifiedBy)
        {
            StatusType = statusType;

            ModifiedBy = modifiedBy;
            ModifiedUtc = DateTime.UtcNow;
        }
    }
}
