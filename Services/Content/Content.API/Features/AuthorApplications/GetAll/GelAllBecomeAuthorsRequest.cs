using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.AuthorApplications.GetAll;

public class GelAllBecomeAuthorsRequest : IRequest<Response<List<GelAllBecomeAuthorsResponse>>>
{
    public string? Email { get; set; }
    public AuthorApplicationType? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}