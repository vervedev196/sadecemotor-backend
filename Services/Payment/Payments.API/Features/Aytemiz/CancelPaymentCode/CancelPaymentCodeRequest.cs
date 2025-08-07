using MediatR;
using SadeceMotor.Shared.Models;

namespace Payments.API.Features.Aytemiz.CancelPaymentCode;

public class CancelPaymentCodeRequest(string paymentCode) : IRequest<Response<CancelPaymentCodeResponse>>
{
    public Guid AccountId { get; set; }
    public string PaymentCode { get; set; } = paymentCode;
}