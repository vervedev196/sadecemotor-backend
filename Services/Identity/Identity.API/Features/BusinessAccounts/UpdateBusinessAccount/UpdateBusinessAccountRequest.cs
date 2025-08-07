using Identity.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;

namespace Identity.API.Features.BusinessAccounts.UpdateBusinessAccount;

public class UpdateBusinessAccountRequest : IRequest
{
    [JsonIgnore] internal Guid AccountId { get; set; }
    [JsonIgnore] internal string ModifiedBy { get; set; }
    public BusinessType Type { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public string StoreName { get; set; }
    public string StoreDescription { get; set; }
    public string CommercialTitle { get; set; }
    public string Address { get; set; }
    public Guid CityId { get; set; }
    public Guid TownId { get; set; }
    public string KepAddress { get; set; }
    public string TaxAdministration { get; set; }
    public string TaxNumber { get; set; }
    public string IdentityNumber { get; set; }
    public string Phone { get; set; }
    public string LandPhone { get; set; }
    public string MersisNumber { get; set; }
    public IFormFile TaxCertificateFile { get; set; }
    public IFormFile AuthorizedSignatures { get; set; }
    public IFormFile ComplianceCertificate { get; set; }
    public IFormFile StoreLogo { get; set; }
    internal string? Role { get; set; }
}