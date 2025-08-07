using MediatR;

namespace Content.API.Features.CourseAccounts.ActivateCourseAccountPayment;

public class ActivateCourseAccountPaymentRequest : IRequest
{
    public Guid AccountId { get; set; }
    public Guid CourseId { get; set; }
    public Guid PaymentId { get; set; }
}