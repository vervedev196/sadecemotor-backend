using MediatR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Models;

namespace Payments.API.Features.Payments.Check;

public class PaymentCheckRequest : IRequest<Response<PaymentCheckResponse>>
{
    [JsonConverter(typeof(StringEnumConverter))]
    public TransactionType TransactionType { get; set; }

    public Guid? PaymentId { get; set; }
}