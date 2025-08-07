using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Payment.PaymentSummary;

public class PaymentSummaryRequest(Guid accountId, Guid classifiedAdId) : IRequest<Response<PaymentSummaryResponse>>
{
    [JsonIgnore]
    public Guid AccountId { get; } = accountId;
    public Guid ClassifiedAdId { get; } = classifiedAdId;
}