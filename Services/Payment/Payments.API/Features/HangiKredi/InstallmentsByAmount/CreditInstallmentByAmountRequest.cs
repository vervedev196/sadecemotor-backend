using MediatR;

namespace Payments.API.Features.HangiKredi.InstallmentsByAmount;

public class CreditInstallmentByAmountRequest(int categoryId,int amount) : IRequest<CreditInstallmentByAmountResponse>
{
    public int CategoryId { get; } = categoryId;
    public int Amount { get; } = amount;
}