using MediatR;
using Payments.API.Exceptions;
using Payments.Data.Relational.Interfaces;
using Payments.Data.Relational.Specifications.AytemizPayments;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace Payments.API.Features.Aytemiz.CheckPayment;

public class AytemizCheckPaymentRequestHandler(IAytemizPaymentRepository aytemizPaymentRepository) : IRequestHandler<AytemizCheckPaymentRequest, Response<AytemizCheckPaymentResponse>>
{
    public async Task<Response<AytemizCheckPaymentResponse>> Handle(AytemizCheckPaymentRequest request, CancellationToken cancellationToken)
    {
        var payment = aytemizPaymentRepository.Get(new GetAytemizPaymentsByIdSpecification(request.PaymentId));
        if (payment is null)
        {
            throw new PaymentFailedException($"Payment with Id {request.PaymentId} not found");
        }

        var response = new AytemizCheckPaymentResponse
        {
            Amount = payment.Amount,
            PlateNumber = payment.PlateNumber,
            Success = payment.Success.GetValueOrDefault(false),
            MobilePaymentCode = payment.MobilePaymentCode,
            ExpireDate = payment.ExpireDate,
            PaymentDate = payment.CreatedUtc,
            ErrorMessage = payment.ErrorMessage
        };

        return new Response<AytemizCheckPaymentResponse>(response);
    }
}