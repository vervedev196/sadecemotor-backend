using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.ContactForms.GetAll;

public class GetAllContactFormRequest(string searchTerm, ContactFormStatusType? status, int pageIndex, int pageSize) : IRequest<PagedResponse<GetAllContactFormResponse>>
{
    public string? SearchTerm { get; set; } = searchTerm;
    public ContactFormStatusType? Status { get; set; } = status;
    public ContactFormType? Type { get; set; }
    public int PageIndex { get; set; } = pageIndex;
    public int PageSize { get; set; } = pageSize;
}