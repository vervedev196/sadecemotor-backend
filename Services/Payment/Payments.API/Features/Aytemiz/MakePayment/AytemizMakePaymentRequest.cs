using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Payments.API.Features.Aytemiz.MakePayment;

public class AytemizMakePaymentRequest() : IRequest<AytemizMakePaymentResponse>
{
    public Guid AccountId { get; set; }
    public decimal? Amount { get; set; }
    public string? CardOwner { get; set; }
    public string? Pan { get; set; }
    public int? ExpiryMonth { get; set; }
    public int? ExpiryYear { get; set; }
    public int? CVV { get; set; }
    public bool? SaveCard { get; set; }
    public string? CardToken { get; set; }
    public string? PlateNumber { get; set; }
    
}