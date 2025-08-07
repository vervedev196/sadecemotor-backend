namespace Payments.Consumer.Services.Invoice;

public class SendInvoiceModel
{
    public DateTime InvoiceDate { get; set; }
    public string InvoiceProfile { get; set; }
    public string InvoiceTypeCode { get; set; }
    public string InvoiceNote { get; set; }
    public string DocumentCurrencyCode { get; set; }
    public string Body { get; set; }
    public string InvoiceNumber { get; set; }
    public string WebsiteName { get; set; }
    public string SenderAlias { get; set; }
    public string SenderTaxNumber { get; set; }
    public string SenderTaxSchemeId { get; set; }
    public string SenderFirmName { get; set; }
    public string SenderBuildingName { get; set; }
    public string SenderCitySubDivisionName { get; set; }
    public string SenderCityName { get; set; }
    public string SenderCountryName { get; set; }
    public string SenderCountryCode { get; set; }
    public string SenderTaxSchemeName { get; set; }
    public string ReceiverAlias { get; set; }
    public string ReceiverTaxNumber { get; set; }
    public string ReceiverTaxSchemeId { get; set; }
    public string ReceiverName { get; set; }
    public string ReceiverBuildingName { get; set; }
    public string ReceiverCitySubDivisionName { get; set; }
    public string ReceiverCityName { get; set; }
    public string ReceiverCountryName { get; set; }
    public string ReceiverCountryCode { get; set; }
    public string ReceiverTaxSchemeName { get; set; }
    public string ReceiverContactEmail { get; set; }
    public string ReceiverPersonFirstName { get; set; }
    public string ReceiverPersonLastName { get; set; }
    public List<InvoiceAllowanceCharge> InvoiceAllowanceCharges { get; set; }
    public List<InvoiceTaxTotal> InvoiceTaxTotals { get; set; }
    public InvoiceLegalMonetaryTotal InvoiceLegalMonetaryTotal { get; set; }
    public List<InvoiceLineItem> InvoiceLineItems { get; set; }
}

public class InvoiceAllowanceCharge
{
    public decimal MultiplierFactorNumeric { get; set; }
    public decimal Amount { get; set; }
}

public class InvoiceTaxTotal
{
    public decimal Amount { get; set; }
    public List<InvoiceTaxSubTotal> InvoiceTaxSubTotals { get; set; }
}

public class InvoiceTaxSubTotal
{
    public decimal TaxableAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public int CalculationSequenceNumeric { get; set; }
    public decimal Percent { get; set; }
    public InvoiceTaxCategory InvoiceTaxCategory { get; set; }
}

public class InvoiceTaxCategory
{
    public string TaxName { get; set; }
    public string TaxTypeCode { get; set; }
}

public class InvoiceLegalMonetaryTotal
{
    public decimal LineExtensionAmount { get; set; }
    public decimal TaxExclusiveAmount { get; set; }
    public decimal TaxInclusiveAmount { get; set; }
    public decimal AllowanceTotalAmount { get; set; }
    public decimal PayableAmount { get; set; }
}

public class InvoiceLineItem
{
    public string Id { get; set; }
    public string QuantityUnitCode { get; set; }
    public int QuantityValue { get; set; }
    public decimal LineExtensionValue { get; set; }
    public InvoiceTaxTotal InvoiceTaxTotal { get; set; }
    public string ItemName { get; set; }
    public decimal Price { get; set; }
}