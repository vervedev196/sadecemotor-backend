using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Payments.Data.Relational.Entities;

public class AytemizPayment : Entity
{
    public Guid AytemizPaymentId { get; set; }

    public Guid AccountId { get; protected set; }
    public string AytemizId { get; protected set; }
    public string PlateNumber { get; protected set; }
    public string? MobilePaymentCode { get; protected set; }
    public decimal? Amount { get; protected set; }
    public DateTime? ExpireDate { get; protected set; }
    public bool? Completed { get; protected set; }
    public DateTime? CompletedAt { get; protected set; }

    public string? LastStep { get; protected set; }
    public bool? Success { get; protected set; }
    public string? ErrorMessage { get; protected set; }

    public string? CallBackRequest { get; protected set; }
    public string? SessionToken { get; protected set; }
    public string? PreAuthRequest { get; protected set; }
    public string? PreAuthResponse { get; protected set; }

    public int AytemizTxId { get; set; }

    public AytemizPayment()
    {
        
    }

    public AytemizPayment(Guid accountId)
    {
        AytemizPaymentId = Guid.NewGuid();
        CreatedUtc = DateTime.UtcNow;
        Completed = false;

        AccountId = accountId;
    }

    public void SetPlate(string plateNumber)
    {
        PlateNumber = plateNumber;
    }

    public void SetAytemizId(string aytemizId)
    {
        AytemizId = aytemizId;
    }
    
    public void SetAmount(decimal amount)
    {
        Amount = amount;
    }

    public void SetStep(string step)
    {
        LastStep = step;
    }
    
    public void SetStatus(bool success, string error)
    {
        Success = success;
        ErrorMessage = error;
    }

    public void SetSessionToken(string sessionToken)
    {
        SessionToken = sessionToken;
    }

    public void SetPreAuthRequest(string request)
    {
        PreAuthRequest = request;
    }

    public void SetPreAuthResponse(string response)
    {
        PreAuthResponse = response;
    }

    public void SetCallbackRequest(string request)
    {
        CallBackRequest = request;
    }
    

    public void SetMobilePaymentCode(string? mobilePaymentCode, DateTime? expireDate)
    {
        Completed = true;
        Success = true;
        CompletedAt = DateTime.UtcNow;
        ErrorMessage = string.Empty;
        MobilePaymentCode = mobilePaymentCode;
        ExpireDate = expireDate;
    }

    public void SetCompleted()
    {
        Completed = true;
        CompletedAt = DateTime.UtcNow;
    }
}