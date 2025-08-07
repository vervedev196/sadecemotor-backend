using SadeceMotor.Shared.Enums;

namespace Payments.API.Features.CMS.PaymentsList.GetBySearchAndFilter;

public class GetPaymentsBySearchAndFilterResponse
{
    public Guid PaymentId { get; set; }
    public Guid ModuleItemId { get; set; } // ListingId
    public TransactionType? TransactionType { get; set; } // Module Tipi - ex: Listing, Package
    public Decimal Amount { get; set; }
    public string CardNumber { get; set; }
    public bool Completed { get; set; }
    public DateTime CreatedUtc { get; set; }
    public Guid AccountId { get; set; }
    public List<string> ItemNames { get; set; }
    public string? InvoiceNumber { get; set; }
    public GetPaymentsBySearchAndFilterResponseAccount Account { get; set; }
}

public class GetPaymentsBySearchAndFilterResponseAccount
{
    public Guid AccountId { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}