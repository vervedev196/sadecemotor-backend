using Marketplace.Data.Relational.Enums;

namespace Marketplace.API.Features.Companies.GetAll;

public class GetAllCompaniesResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? ImageUrl { get; set; }
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public StatusType? StatusType { get; set; }

    public GetAllCompaniesResponseCity? City { get; set; }
    public GetAllCompaniesResponseTown? Town { get; set; }
}

public class GetAllCompaniesResponseCity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetAllCompaniesResponseTown
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}