using SadeceMotor.Shared.Services.Aytemiz.ResponseModels;

namespace Payments.API.Features.Aytemiz.ListPaymentCode;

public class ListPaymentCodeResponse
{
    public string Filter { get; set; }
    public List<PaymentCodeResponse> PaymentCodes { get; set; }
}


public class PaymentCodeResponse
{
    public int PaymentCode { get; set; }
    public AytemizPaymentCodeStatus PaymentCodeStatus { get; set; }
    public double? MoneyAmount { get; set; }
    public double? UsedMoneyAmount { get; set; }
    public DateTime? ExpireDate { get; set; }
    public string? PlateNumber { get; set; }
    public string? StationInfo { get; set; }
    public double? LiterAmount { get; set; }
    public string? ProductCode { get; set; }
    public DateTime? InsertionTime { get; set; }
    public object? PartnerTxId { get; set; }
    public object? CodeId { get; set; }
}