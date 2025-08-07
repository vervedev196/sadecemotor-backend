using Marketplace.Data.Relational.Enums;

namespace Marketplace.API.Features.Companies.Create;

public class CreateCompanyResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? ImageUrl { get; set; }
    public StatusType StatusType { get; set; }
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public CreateCompanyResponseCity? City { get; set; }
    public CreateCompanyResponseTown? Town { get; set; }
}

public class CreateCompanyResponseCity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class CreateCompanyResponseTown
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}