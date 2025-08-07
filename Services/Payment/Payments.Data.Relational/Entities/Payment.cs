using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace Payments.Data.Relational.Entities;

public class Payment : Entity
{
    public Guid PaymentId { get; protected set; }
    public Guid CustomerId { get; protected set; }
    public Guid TransactionId { get; protected set; }
    public Guid CartId { get; protected set; }
    public TransactionType TransactionType { get; protected set; }
    public string? CardNumber { get; protected set; }
    public string? CardHolderName { get; protected set; }
    public string? ExpMonth { get; protected set; }
    public string? ExpYear { get; protected set; }
    public string? ReturnUrl { get; protected set; }
    public string? HashValue { get; protected set; }
    public string? Response { get; protected set; }
    public decimal Amount { get; protected set; }
    public string Currency { get; protected set; }
    public bool Completed { get; protected set; }
    public string? ReceiptId { get; protected set; }
    public string? ResultCode { get; protected set; }
    public string? ResultDescription { get; protected set; }
    public string? InvoiceNumber { get; protected set; }
    public string? InvoiceId { get; protected set; }
    public string? InvoiceXml { get; protected set; }

    public Cart Cart { get; protected set; }
    
    private Payment()
    {
    }

    public Payment(Guid customerId, 
        Guid cartId, 
        TransactionType transactionType, 
        decimal amount, 
        string currency, 
        string? cardHolderName, 
        string? cardNumber, 
        string? expMonth, 
        string? expYear,
        string returnUrl)
    {
        cardNumber = cardNumber?.Replace(" ", "");
        PaymentId = Guid.NewGuid();
        CustomerId = customerId;
        TransactionId = Guid.NewGuid();
        TransactionType = transactionType;
        CartId = cartId;
        Amount = amount;
        Currency = currency;
        CardHolderName = cardHolderName;
        CardNumber = $"{cardNumber?[..4]}********{cardNumber?[12..16]}";
        ExpMonth = expMonth;
        ExpYear = expYear;
        ReturnUrl = returnUrl;

        CreatedBy = "System";
        CreatedUtc = DateTime.UtcNow;
    }

    public void AddResponse(string? response)
    {
        Response = response;
        ModifiedBy = "System";
        ModifiedUtc = DateTime.UtcNow;
    }

    public void MarkAsCompleted()
    {
        Completed = true;
        ModifiedBy = "System";
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeHashValue(string hashValue)
    {
        HashValue = hashValue;
        ModifiedBy = "System";
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void SetReceiptId(string receiptId)
    {
        ReceiptId = receiptId;
    }
    
    public void SetInvoiceNumber(string invoiceNumber)
    {
        InvoiceNumber = invoiceNumber;
    }
    
    public void SetInvoiceXml(string invoiceXml)
    {
        InvoiceXml = invoiceXml;
    }
    
    public void SetInvoiceId(string invoiceId)
    {
        InvoiceId = invoiceId;
    }
    
    public void SetResultInfo(string? resultCode, string resultDescription)
    {
        ResultCode = resultCode;
        ResultDescription = resultDescription;
    }
}