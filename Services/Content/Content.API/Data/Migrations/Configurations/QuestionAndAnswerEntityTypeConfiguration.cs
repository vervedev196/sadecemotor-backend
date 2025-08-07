using Content.API.Data.Entities;
using Content.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Content.API.Data.Migrations.Configurations;

public class QuestionAndAnswerEntityTypeConfiguration : IEntityTypeConfiguration<QuestionAndAnswer>
{
    public void Configure(EntityTypeBuilder<QuestionAndAnswer> builder)
    {
        builder.ToTable("question_and_answer");
        builder.HasKey(qAndA => qAndA.QuestionAndAnswerId);

        builder.Property(qAndA => qAndA.QuestionAndAnswerId).HasColumnName("id");
        builder.Property(qAndA => qAndA.Question).HasColumnName("question");
        builder.Property(qAndA => qAndA.Answer).HasColumnName("answer");
        builder.Property(qAndA => qAndA.ListingOrder).HasColumnName("order");
        builder.Property(qAndA => qAndA.ShowOnHomepage).HasColumnName("show_on_homepage");
        builder.Property(qAndA => qAndA.Status).HasColumnName("status").HasConversion<EnumConverter<QuestionAnswerStatusType>>();
        builder.Property(qAndA => qAndA.ModuleType).HasColumnName("module_type").HasConversion<EnumConverter<QuestionAnswerModuleType>>();

        builder.Property(qAndA => qAndA.CreatedBy).HasColumnName("created_by");
        builder.Property(qAndA => qAndA.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(qAndA => qAndA.ModifiedBy).HasColumnName("modified_by");
        builder.Property(qAndA => qAndA.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();

        builder.HasQueryFilter(qAndA => !qAndA.DeletedUtc.HasValue);
    }
}