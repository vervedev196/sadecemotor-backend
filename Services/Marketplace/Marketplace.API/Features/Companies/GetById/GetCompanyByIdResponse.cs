using Marketplace.Data.Relational.Enums;

namespace Marketplace.API.Features.Companies.GetById;

public class GetCompanyByIdResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? ImageUrl { get; set; }
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public StatusType StatusType { get; set; }

    public GetCompanyByIdResponseCity? City { get; set; }
    public GetCompanyByIdResponseTown? Town { get; set; }
}

public class GetCompanyByIdResponseCity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}

public class GetCompanyByIdResponseTown
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}