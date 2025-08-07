using SadeceMotor.Shared.Services.Eids.Models;

namespace SadeceMotor.Shared.Services.Eids;

public interface IEidsClient
{
    string GetAuthenticationUrl();
    Task<PersonInformationResponse> GetPersonInformationAsync(string yetkiKodu, string? taxNumber, string gsmNumber, CancellationToken cancellationToken = default);
}