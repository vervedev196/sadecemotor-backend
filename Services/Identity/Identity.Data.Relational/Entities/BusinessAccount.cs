using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Entities;

public class BusinessAccount : Entity
{
    public Guid BusinessAccountId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public string Name { get; protected set; }
    public string? CommercialTitle { get; protected set; }

    public string Phone { get; protected set; }
    public string? LandPhone { get; protected set; }
    public string Email { get; protected set; }

    public Guid? CityId { get; protected set; }
    public Guid? TownId { get; protected set; }
    public string Address { get; protected set; }

    public string? StoreName { get; protected set; }
    public string? StoreLogoUrl { get; protected set; }
    public string? StoreDescription { get; protected set; }

    public BusinessType Type { get; protected set; }
    public string? IdentityNumber { get; protected set; }
    public string? TaxAdministration { get; protected set; }
    public string? TaxNumber { get; protected set; }
    public string? TaxCertificateUrl { get; protected set; }
    public string? ComplianceCertificateUrl { get; protected set; }
    public string? AuthorizedSignaturesUrl { get; protected set; }
    public string? MersisNumber { get; protected set; }
    public string? KepAddress { get; protected set; }
    public virtual Account Account { get; protected set; }

    public string AgreementVersion { get; protected set; }
    public BusinessAccountStatus Status { get; protected set; }

    private BusinessAccount()
    {
    }

    public BusinessAccount(Guid accountId, string name, string phone, string email,
        string address, BusinessType type, string taxAdministration, string? taxNumber, string identityNumber)
    {
        BusinessAccountId = Guid.NewGuid();
        Status = BusinessAccountStatus.WaitingForApproval;
        AccountId = accountId;
        Name = name;
        Phone = phone;
        Email = email;
        Address = address;
        Type = type;
        TaxAdministration = taxAdministration;
        TaxNumber = taxNumber ?? string.Empty;
        IdentityNumber = identityNumber;
        AgreementVersion = "1.0";
    }

    public void SetStoreInfo(string storeName, string storeDescription, string storeLogoUrl)
    {
        StoreName = storeName;
        StoreDescription = storeDescription;
        StoreLogoUrl = storeLogoUrl;
    }

    public void SetBusinessInfo(BusinessType businessType, string commercialTitle, Guid cityId, Guid townId,
        string addressDetail, string taxAdministration,
        string taxNumber, string identityNumber, string landPhone, string mersisNumber, string kepAddress,
        string taxCertificateUrl, string authorizedSignaturesUrl, string complianceCertificateUrl)
    {
        Type = businessType;
        CommercialTitle = commercialTitle;
        CityId = cityId;
        TownId = townId;
        Address = addressDetail;
        TaxAdministration = taxAdministration;
        TaxNumber = taxNumber;
        IdentityNumber = identityNumber;
        LandPhone = landPhone;
        MersisNumber = mersisNumber;
        KepAddress = kepAddress;
        TaxCertificateUrl = taxCertificateUrl;
        AuthorizedSignaturesUrl = authorizedSignaturesUrl;
        ComplianceCertificateUrl = complianceCertificateUrl;
    }

    public void SetStatus(BusinessAccountStatus status)
    {
        Status = status;
    }

    public void UpdateBusinessAccount(BusinessType businessType, string email, string name, string storeName, string storeDescription, string commercialTitle,
        string address, Guid cityId, Guid townId, string kepAddress, string taxAdministration, string taxNumber,
        string identityNumber, string phone ,string landPhone, string mersisNumber, string taxCertificateUrl, string authorizedSignaturesUrl, string complianceCertificateU, string storeLogoUrl, string modifiedBy)
    {
        Type = businessType;
        Email = email;
        Name = name;
        StoreName = storeName;
        StoreDescription = storeDescription;
        CommercialTitle = commercialTitle;
        Address = address;
        CityId = cityId;
        TownId = townId;
        KepAddress = kepAddress;
        TaxAdministration = taxAdministration;
        TaxNumber = taxNumber;
        IdentityNumber = identityNumber;
        Phone = phone;
        LandPhone = landPhone;
        MersisNumber = mersisNumber;
        TaxCertificateUrl = taxCertificateUrl;
        AuthorizedSignaturesUrl = authorizedSignaturesUrl;
        ComplianceCertificateUrl = complianceCertificateU;
        StoreLogoUrl = storeLogoUrl;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void RemoveTaxCertificate(string modifiedBy)
    {
        TaxCertificateUrl = null;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void RemoveStoreLogo(string modifiedBy)
    {
        StoreLogoUrl = null;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}