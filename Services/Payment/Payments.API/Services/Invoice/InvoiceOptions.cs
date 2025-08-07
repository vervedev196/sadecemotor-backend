namespace Payments.Consumer.Services.Invoice;

public class InvoiceOptions
{
    public string Username { get; set; }
    public string Password { get; set; }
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
}