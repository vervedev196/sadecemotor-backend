using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Converters;
using Marketplace.Data.Relational.Entities;
using Marketplace.Data.Relational.Enums;

namespace Marketplace.Data.Relational.Migrations.Configurations;

public class OpportunityCategoryEntityTypeConfiguration : IEntityTypeConfiguration<OpportunityCategory>
{
    public void Configure(EntityTypeBuilder<OpportunityCategory> builder)
    {
        builder.ToTable("opportunity_categories");
        builder.HasKey(opportunityCategories => opportunityCategories.OpportunityCategoryId);

        builder.Property(opportunityCategories => opportunityCategories.OpportunityCategoryId).HasColumnName("id");
        builder.Property(opportunityCategories => opportunityCategories.Name).HasColumnName("name");
        builder.Property(opportunityCategories => opportunityCategories.ImageUrl).HasColumnName("image_url");
        builder.Property(opportunityCategories => opportunityCategories.MobileImageUrl).HasColumnName("mobile_image_url");
        builder.Property(opportunityCategories => opportunityCategories.IconUrl).HasColumnName("icon_url");
        builder.Property(opportunityCategories => opportunityCategories.IsComingSoon).HasColumnName("is_coming_soon");
        builder.Property(opportunityCategories => opportunityCategories.Order).HasColumnName("order");
        builder.Property(opportunityCategories => opportunityCategories.ShowOnHomepage).HasColumnName("show_on_homepage");
        builder.Property(opportunityCategories => opportunityCategories.Slug).HasColumnName("slug");
        builder.Property(opportunityCategories => opportunityCategories.StatusType).HasColumnName("status_type").HasConversion<EnumConverter<StatusType>>();

        builder.Property(opportunityCategories => opportunityCategories.CategoryType).HasColumnName("category_type").HasConversion<EnumConverter<CategoryType>>();

        builder.Property(opportunityCategories => opportunityCategories.CreatedBy).HasColumnName("created_by");
        builder.Property(opportunityCategories => opportunityCategories.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(opportunityCategories => opportunityCategories.ModifiedBy).HasColumnName("modified_by");
        builder.Property(opportunityCategories => opportunityCategories.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(opportunityCategories => opportunityCategories.DeletedBy).HasColumnName("deleted_by");
        builder.Property(opportunityCategories => opportunityCategories.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();

        builder.HasQueryFilter(opportunityCategories => !opportunityCategories.DeletedUtc.HasValue);
    }
}