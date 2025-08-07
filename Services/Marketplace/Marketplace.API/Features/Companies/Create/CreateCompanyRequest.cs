using MediatR;
using Marketplace.Data.Relational.Enums;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.Companies.Create;

public class CreateCompanyRequest : IRequest<Response<CreateCompanyResponse>>
{
    public string Name { get; set; }
    public IFormFile? Image { get; set; }
    public StatusType StatusType { get; set; }
    public string? Address { get; set; }
    public Guid? CityId { get; set; }
    public Guid? TownId { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    [JsonIgnore] internal string CreatedBy { get; set; }
}