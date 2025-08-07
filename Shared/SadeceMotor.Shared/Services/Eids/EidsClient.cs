using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SadeceMotor.Shared.Services.Eids.Models;

namespace SadeceMotor.Shared.Services.Eids;

public class EidsClient(IHttpClientFactory httpClientFactory, IConfiguration configuration) : IEidsClient
{
    public string GetAuthenticationUrl()
    {
        const string url = "https://eids.ticaret.gov.tr/oturum?firmaKodu=";
        return $"{url}{configuration["Eids:CompanyCode"]}";
    }

    public async Task<PersonInformationResponse> GetPersonInformationAsync(string yetkiKodu, string? taxNumber, string gsmNumber, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient();
        var body = new PersonInformationRequest
        {
            AuthorizationCode = yetkiKodu,
            Phone = gsmNumber,
            TaxNumber = taxNumber
        };

        const string url = "https://ws.gtb.gov.tr:8443/EidsApi/Kullanici/GetKullaniciKodu";
        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json"),
        };

        var authentication = $"{configuration["Eids:Username"]}:{configuration["Eids:Password"]}";
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(authentication)));

        var response = await client.SendAsync(request, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var person = JsonConvert.DeserializeObject<PersonInformationResponse>(content);
        return person;
    }
}