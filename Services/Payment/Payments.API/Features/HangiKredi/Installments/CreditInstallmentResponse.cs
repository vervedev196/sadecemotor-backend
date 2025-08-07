namespace Payments.API.Features.HangiKredi.Installments;

public class CreditInstallmentResponse
{
    public string Status { get; set; }
    public List<decimal> Data { get; set; }
    public string Message { get; set; }
}