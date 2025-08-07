using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Payment.History;

public class GetPaymentHistoryRequest : IRequest<PagedResponse<GetPaymentHistoryResponse>>
{
    public Guid AccountId { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}