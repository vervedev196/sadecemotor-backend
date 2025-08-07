using MediatR;

namespace Payments.API.Features.HangiKredi.ProductDetail;

public class CreditProductDetailRequest(int categoryId,int productId,int amount,int installment) : IRequest<CreditProductDetailResponse>
{
    public int CategoryId { get; } = categoryId;
    public int ProductId { get; } = productId;
    public int Amount { get; } = amount;
    public int Installment { get; } = installment;
}