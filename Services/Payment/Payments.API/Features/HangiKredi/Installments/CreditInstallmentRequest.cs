using MediatR;

namespace Payments.API.Features.HangiKredi.Installments;

public class CreditInstallmentRequest(int categoryId) : IRequest<CreditInstallmentResponse>
{
    public int CategoryId { get; } = categoryId;
}