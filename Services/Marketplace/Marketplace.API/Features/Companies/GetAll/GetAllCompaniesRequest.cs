using MediatR;
using Marketplace.Data.Relational.Enums;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.Companies.GetAll;

public class GetAllCompaniesRequest : IRequest<PagedResponse<GetAllCompaniesResponse>>
{
    public Guid? CityId { get; set; }
    public Guid? TownId { get; set; }
    public StatusType? StatusType { get; set; }
    public string? SearchTerm { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}