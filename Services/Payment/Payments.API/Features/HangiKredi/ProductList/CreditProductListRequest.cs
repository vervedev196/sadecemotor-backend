using MediatR;
using Newtonsoft.Json;

namespace Payments.API.Features.HangiKredi.ProductList;

public class CreditProductListRequest(
    int categoryId,
    int amount,
    int installment,
    int? sub_category_id = null) : IRequest<CreditProductListResponse>
{
    [JsonProperty("category_id")]
    public int CategoryId { get; } = categoryId;
    [JsonProperty("amount")]
    public int Amount { get; } = amount;   
    [JsonProperty("installment")]
    public int Installment { get; } = installment;
    [JsonProperty("sub_category_id")]
    public int? SubCategoryId { get; } = sub_category_id;
}