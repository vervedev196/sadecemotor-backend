using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Aytemiz.RegisterAytemizCustomer;

public class RegisterAytemizCustomerRequest : IRequest<Response<RegisterAytemizCustomerResponse>>
{
    public Guid AccountId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    /// <summary>
    /// Cep Telefonu Numarası
    /// </summary>
    public string MobileNumber { get; set; }
    /// <summary>
    /// Plaka
    /// </summary>
    public string PlateNumber { get; set; }
    public string Email { get; set; }
    /// <summary>
    /// Müşteri Sözleşme Onayı
    /// </summary>
    public bool AgreementApproval { get; set; }
    /// <summary>
    /// TCKN
    /// </summary>
    public string GovernmentId { get; set; }
    public string CityCode { get; set; }
    public string CountyCode { get; set; }
}