using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Aytemiz.RequestModels;

public class CreateMobilePaymentCustomer : AytemizAuthConfig
{
    public string FirstName { get; protected set; }
    public string LastName { get; protected set; }
    /// <summary>
    /// Cep Telefonu Numarası
    /// </summary>
    public string MobileNumber { get; protected set; }
    /// <summary>
    /// Plaka
    /// </summary>
    public string PlateNumber { get; protected set; }
    public string Email { get; protected set; }
    /// <summary>
    /// Müşteri Sözleşme Onayı
    /// </summary>
    public bool AgreementApproval { get; protected set; }
    /// <summary>
    /// Müşteri Sözleşme Onay Tarihi
    /// </summary>
    public DateTime AgreementApprovalDate { get; protected set; }
    /// <summary>
    /// Müşteri Id
    /// </summary>
    [JsonProperty("CustomerID")]

    public string CustomerId { get; protected set; }
    /// <summary>
    /// TCKN
    /// </summary>
    [JsonProperty("GovernmentID")]
    public string GovernmentId { get; protected set; }
    public string CityCode { get; protected set; }
    public string CountyCode { get; protected set; }

    public CreateMobilePaymentCustomer(string firstName, string lastName, string mobileNumber, string plateNumber, string email, string governmentId, string cityCode, string countyCode)
    {
        FirstName = firstName;
        LastName = lastName;
        MobileNumber = mobileNumber;
        PlateNumber = plateNumber;
        Email = email;
        GovernmentId = governmentId;
        CityCode = cityCode;
        CountyCode = countyCode;
    }

    public void SetAgreementApproval(DateTime date)
    {
        AgreementApproval = true;
        AgreementApprovalDate = date;
    }

    public void SetCustomerId(int accountId)
    {
        CustomerId = accountId.ToString();
    }
    
    


}