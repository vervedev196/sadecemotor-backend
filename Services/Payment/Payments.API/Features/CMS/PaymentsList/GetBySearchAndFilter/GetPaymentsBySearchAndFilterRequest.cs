using MediatR;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Models;

namespace Payments.API.Features.CMS.PaymentsList.GetBySearchAndFilter;

public class GetPaymentsBySearchAndFilterRequest : IRequest<PagedResponse<GetPaymentsBySearchAndFilterResponse>>
{
    public string? SearchTerm { get; set; } // ex: ListingId / email / username
    public List<Guid>? ProductTypeIds { get; set; } // Gazla Paket Id'si
    public TransactionType? TransactionType { get; set; } // Module Tipi - ex: Listing, Package
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}