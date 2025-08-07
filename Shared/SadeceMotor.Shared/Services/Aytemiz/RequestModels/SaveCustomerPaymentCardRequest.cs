using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Aytemiz.RequestModels;

public class SaveCustomerPaymentCardRequest : AytemizAuthConfig
{
    public string MobilePhone { get; set; }
    /// <summary>
    /// Kart eşleştirme sonucunda alınan kartın token bilgisi
    /// kartın MSU EWalletAddCard servisine kayıt edilmesi sonucunda alınan kart cardToken bilgisidir.
    /// </summary>
    public string PaymentCardId { get; set; }
    /// <summary>
    /// Kartın hesap kesim tarihi
    /// </summary>
    public int CutOffDate { get; set; }
    public int CardLastDate { get; set; }

    [JsonProperty("CardSecurityCode")]
    public string CardSecurityCode { get; set; }

    [JsonProperty("CardOrder")]
    public int CardOrder { get; set; }

}