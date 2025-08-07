using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Marketplace.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Converters;
using Marketplace.Data.Relational.Enums;

namespace Marketplace.Data.Relational.Migrations.Configurations
{
    public class OpportunityCategoryCampaignEntityTypeConfiguration : IEntityTypeConfiguration<OpportunityCategoryCampaign>
    {
        public void Configure(EntityTypeBuilder<OpportunityCategoryCampaign> builder)
        {
            builder.ToTable("opportunity_category_campaigns");
            builder.HasKey(categoryCampaigns => categoryCampaigns.OpportunityCategoryCampaignId);

            builder.Property(categoryCampaigns => categoryCampaigns.OpportunityCategoryCampaignId).HasColumnName("id");
            builder.Property(categoryCampaigns => categoryCampaigns.OpportunityCategoryId).HasColumnName("opportunity_category_id");
            builder.Property(categoryCampaigns => categoryCampaigns.CompanyId).HasColumnName("company_id");
            builder.Property(categoryCampaigns => categoryCampaigns.Title).HasColumnName("title");
            builder.Property(categoryCampaigns => categoryCampaigns.ImageUrl).HasColumnName("image_url");
            builder.Property(categoryCampaigns => categoryCampaigns.Order).HasColumnName("order");
            builder.Property(categoryCampaigns => categoryCampaigns.Url).HasColumnName("url");
            builder.Property(categoryCampaigns => categoryCampaigns.Slug).HasColumnName("slug");
            builder.Property(categoryCampaigns => categoryCampaigns.ShowOnHomepage).HasColumnName("show_on_homepage");
            builder.Property(categoryCampaigns => categoryCampaigns.StartDate).HasColumnName("start_date").HasConversion<DateTimeConverter>();
            builder.Property(categoryCampaigns => categoryCampaigns.EndDate).HasColumnName("end_date").HasConversion<DateTimeConverter>();
            builder.Property(categoryCampaigns => categoryCampaigns.StatusType).HasColumnName("status_type").HasConversion<EnumConverter<StatusType>>();

            builder.Property(categoryCampaigns => categoryCampaigns.CreatedBy).HasColumnName("created_by");
            builder.Property(categoryCampaigns => categoryCampaigns.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
            builder.Property(categoryCampaigns => categoryCampaigns.ModifiedBy).HasColumnName("modified_by");
            builder.Property(categoryCampaigns => categoryCampaigns.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
            builder.Property(categoryCampaigns => categoryCampaigns.DeletedBy).HasColumnName("deleted_by");
            builder.Property(categoryCampaigns => categoryCampaigns.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();

            builder.HasQueryFilter(categoryCampaigns => !categoryCampaigns.DeletedUtc.HasValue);
        }
    }
}
