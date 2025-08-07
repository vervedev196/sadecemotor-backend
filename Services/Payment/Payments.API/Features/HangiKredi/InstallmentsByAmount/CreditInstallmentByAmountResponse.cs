namespace Payments.API.Features.HangiKredi.InstallmentsByAmount;

public class CreditInstallmentByAmountResponse
{
    public string Status { get; set; }
    public List<decimal> Data { get; set; }
    public string Message { get; set; }
}