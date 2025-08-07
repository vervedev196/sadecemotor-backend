using MediatR;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Models;

namespace Payments.API.Features.Payments.CreateUrl;

public class CreateUrlRequest : IRequest<Response<CreateUrlResponse>>
{
    public string FullName { get; set; }
    public string CardNumber { get; set; }
    public string ExpMonth { get; set; }
    public string ExpYear { get; set; }
    public string Cvc { get; set; }
    public string ReturnUrl { get; set; }
    public Guid AccountId { get; set; }
    public TransactionType TransactionType { get; set; }
    public Guid ItemId { get; set; }
}