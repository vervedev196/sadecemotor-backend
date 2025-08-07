using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Payments.API.Features.Aytemiz.AytemizCallback;

public class AytemizCallbackRequest(
    string merchantPaymentId,
    string apiMerchantId,
    string paymentSystem,
    string paymentSystemType,
    string paymentSystemEftCode,
    string pgTranDate,
    string pgTranId,
    string pgTranRefId,
    string pgOrderId,
    string pgTranApprCode,
    string customerId,
    decimal amount,
    decimal finalAmount,
    decimal installment,
    string sessionToken,
    string bySavedCard,
    string nameOnCard,
    string random,
    string SD_SHA512,
    string sdSha512,
    string? pgTranErrorText,
    string? pgTranErrorCode,
    string? errorCode,
    string responseCode,
    string responseMsg,
    string bankResponseExtras,
    string merchant,
    string transactionType,
    string orderItem) : LoggableRequest, IRequest<AytemizCallbackResponse>
{
    [JsonIgnore]
    public override LoggableRequestModel Loggable { get; } = new();
    public string merchantPaymentId {get;} = merchantPaymentId;
    public string apiMerchantId {get;} = apiMerchantId;
    public string paymentSystem {get;} = paymentSystem;
    public string paymentSystemType {get;} = paymentSystemType;
    public string paymentSystemEftCode {get;} = paymentSystemEftCode;
    public string pgTranDate {get;} = pgTranDate;
    public string pgTranId {get;} = pgTranId;
    public string pgTranRefId {get;} = pgTranRefId;
    public string pgOrderId {get;} = pgOrderId;
    public string pgTranApprCode {get;} = pgTranApprCode;
    public string customerId {get;} = customerId;
    public decimal amount {get;} = amount;
    public decimal finalAmount {get;} = finalAmount;
    public decimal installment {get;} = installment;
    public string sessionToken {get;} = sessionToken;
    public string bySavedCard {get;} = bySavedCard;
    public string nameOnCard {get;} = nameOnCard;
    public string random {get;} = random;
    public string SD_SHA512 {get;} = SD_SHA512;
    public string sdSha512 {get;} = sdSha512;
    public string pgTranErrorText {get;} = pgTranErrorText;
    public string pgTranErrorCode {get;} = pgTranErrorCode;
    public string errorCode {get;} = errorCode;
    public string responseCode {get;} = responseCode;
    public string responseMsg {get;} = responseMsg;
    public string bankResponseExtras {get;} = bankResponseExtras;
    public string merchant {get;} = merchant;
    public string transactionType {get;} = transactionType;
    public string orderItem {get;} = orderItem;
}