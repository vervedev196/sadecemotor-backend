
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Identity.Data.Relational.Migrations.Configurations;

public class BusinessAccountEntityTypeConfiguration : IEntityTypeConfiguration<BusinessAccount>
{
    public void Configure(EntityTypeBuilder<BusinessAccount> builder)
    {
        builder.ToTable("business_accounts");
        builder.HasKey(acc => acc.BusinessAccountId);

        builder.Property(acc => acc.BusinessAccountId).HasColumnName("id");
        builder.Property(acc => acc.AccountId).HasColumnName("account_id");
        builder.Property(acc => acc.Name).HasColumnName("name");
        builder.Property(acc => acc.CommercialTitle).HasColumnName("commercial_title");
        builder.Property(acc => acc.Phone).HasColumnName("phone");
        builder.Property(acc => acc.LandPhone).HasColumnName("land_phone");
        builder.Property(acc => acc.Email).HasColumnName("email");
        builder.Property(acc => acc.CityId).HasColumnName("city_id");
        builder.Property(acc => acc.TownId).HasColumnName("town_id");
        builder.Property(acc => acc.Address).HasColumnName("address");
        builder.Property(acc => acc.StoreName).HasColumnName("store_name");
        builder.Property(acc => acc.StoreLogoUrl).HasColumnName("store_logo_ur");
        builder.Property(acc => acc.StoreDescription).HasColumnName("store_description");
        builder.Property(acc => acc.Type).HasColumnName("type").HasConversion<EnumConverter<BusinessType>>();
        builder.Property(acc => acc.IdentityNumber).HasColumnName("identity_number");
        builder.Property(acc => acc.TaxAdministration).HasColumnName("tax_administration");
        builder.Property(acc => acc.TaxNumber).HasColumnName("tax_number");
        builder.Property(acc => acc.TaxCertificateUrl).HasColumnName("tax_certificate_url");
        builder.Property(acc => acc.ComplianceCertificateUrl).HasColumnName("compliance_certificate_url");
        builder.Property(acc => acc.AuthorizedSignaturesUrl).HasColumnName("authorized_signatures_url");
        builder.Property(acc => acc.MersisNumber).HasColumnName("mersis_number");
        builder.Property(acc => acc.KepAddress).HasColumnName("kep_address");
        builder.Property(acc => acc.AgreementVersion).HasColumnName("agreement_version");
        builder.Property(acc => acc.Status).HasColumnName("status").HasConversion<EnumConverter<BusinessAccountStatus>>();
        
        builder.Property(fav => fav.CreatedBy).HasColumnName("created_by");
        builder.Property(fav => fav.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(fav => fav.ModifiedBy).HasColumnName("modified_by");
        builder.Property(fav => fav.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.Property(acc => acc.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.DeletedBy).HasColumnName("deleted_by");
        
        builder.HasQueryFilter(classifiedAdPost => !classifiedAdPost.DeletedUtc.HasValue);
    }
}