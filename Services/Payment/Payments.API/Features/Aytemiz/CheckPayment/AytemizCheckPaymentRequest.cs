using MediatR;
using SadeceMotor.Shared.Models;

namespace Payments.API.Features.Aytemiz.CheckPayment;

public class AytemizCheckPaymentRequest : IRequest<Response<AytemizCheckPaymentResponse>>
{
    public Guid PaymentId { get; set; }
}