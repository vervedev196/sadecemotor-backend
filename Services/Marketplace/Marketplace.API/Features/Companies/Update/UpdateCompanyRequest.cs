using MediatR;
using Marketplace.Data.Relational.Enums;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.Companies.Update;

public class UpdateCompanyRequest : LoggableRequest, IRequest
{
    [JsonIgnore] internal Guid CompanyId { get; set; }
    public string Name { get; set; }
    public IFormFile? Image { get; set; }
    public StatusType? StatusType { get; set; }
    public string? Address { get; set; }
    public Guid? CityId { get; set; }
    public Guid? TownId { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    [JsonIgnore] internal string ModifiedBy { get; set; }
    public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
}