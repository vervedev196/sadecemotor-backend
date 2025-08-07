namespace SadeceMotor.Shared.Services.MsuPayment.ResponseModels;

public class QueryCardResponse : MsuServiceResponse
{
    public string CardCount { get; set; }
    public string TotalCardCount { get; set; }
    public List<MsuCardDetails> CardList { get; set; }
}

public class MsuCardDetails
{
    public string CardToken { get; set; }
    public string CardOwner { get; set; }
    public string PanLast4 { get; set; }
    public string Customer { get; set; }
    public string CardHash { get; set; }
    public string CardBin { get; set; }
    public string CardBrand { get; set; }
    public string CardType { get; set; }
    public string CardLevel { get; set; }
    public string CardNetwork { get; set; }
    public string CardIssuer { get; set; }
    public string CardVirtual { get; set; }
    public string CardCountryIso { get; set; }
    public string CardPaymentSystem { get; set; }
    public string CardExpiry { get; set; }
    public string CardName { get; set; }
    public string CreatedDate { get; set; }
    public string LastUpdateDate { get; set; }
    public string BankEftCode { get; set; }
    public string Pan { get; set; }
}