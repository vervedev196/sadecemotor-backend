using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Persons.GetAll;

public class GetAllPersonsRequest(string? searchTerm, int pageIndex, int pageSize) : IRequest<PagedResponse<GetAllPersonsResponse>>
{
    public string? SearchTerm { get; set; } = searchTerm;
    public int PageIndex { get; set; } = pageIndex;
    public int PageSize { get; set; } = pageSize;
}