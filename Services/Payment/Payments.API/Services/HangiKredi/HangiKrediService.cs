using System.Text;
using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Payments.API.Features.HangiKredi.CreditTypes;
using Payments.API.Features.HangiKredi.Installments;
using Payments.API.Features.HangiKredi.InstallmentsByAmount;
using Payments.API.Features.HangiKredi.ProductList;

namespace Payments.API.Services.HangiKredi;

public interface IHangiKrediService
{
    Task<CreditTypeResponse> CreditTypes(CancellationToken cancellationToken = default);
    Task<CreditInstallmentResponse> CreditInstallments(int categoryId, CancellationToken cancellationToken = default);
    Task<CreditInstallmentByAmountResponse> CreditInstallmentsByAmount(int categoryId, int amount, CancellationToken cancellationToken = default);
    Task<CreditServiceProductListRespone> ProductList(CreditProductListRequest request, CancellationToken cancellationToken = default);
    Task<CreditServiceProductDetailResponse> ProductDetail(int creditType, int productId, int amount, int installment, CancellationToken cancellationToken = default);
}

public class HangiKrediService : IHangiKrediService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMapper _mapper;
    private readonly HangiKrediConfig _config;
    private readonly string _baseUrl;

    public HangiKrediService(IHttpClientFactory httpClientFactory,IOptions<HangiKrediConfig> config, IMapper mapper)
    {
        _httpClientFactory = httpClientFactory;
        _mapper = mapper;
        _config = config.Value;
        _baseUrl = _config.Url;
    }

    public async Task<CreditTypeResponse> CreditTypes(CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient();
        
        var url = $"{_baseUrl}/credits/CreditTypes?token={_config.Token}";
        var response = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get, url), cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return BuildResponseModel<CreditTypeResponse>(content);
    }

    public async Task<CreditInstallmentResponse> CreditInstallments(int categoryId,CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient();
        
        var url = $"{_baseUrl}/credits/installments?id={categoryId}&token={_config.Token}";
        var response = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get, url), cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return BuildResponseModel<CreditInstallmentResponse>(content);
    }
    
    public async Task<CreditInstallmentByAmountResponse> CreditInstallmentsByAmount(int categoryId, int amount, CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient();
        
        var url = $"{_baseUrl}/credits/GetInstallmentByCreditTypeAndAmount?creditType={categoryId}&amount={amount}&token={_config.Token}";
        var response = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get, url), cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return BuildResponseModel<CreditInstallmentByAmountResponse>(content);
    }
    
    public async Task<CreditServiceProductListRespone> ProductList(CreditProductListRequest request,CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient();
        
        var url = $"{_baseUrl}/products/list?token={_config.Token}";
        var payload = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");
        var response = await client.PostAsync(url, payload, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return BuildResponseModel<CreditServiceProductListRespone>(content);
    }
    
    public async Task<CreditServiceProductDetailResponse> ProductDetail(int creditType,int productId,int amount,int installment,CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient();
        
        var url = $"{_baseUrl}/products/get?credittype={creditType}&id={productId}&amount={amount}&installment={installment}&token={_config.Token}";
        var response = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get, url), cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return BuildResponseModel<CreditServiceProductDetailResponse>(content);
    }

    private T BuildResponseModel<T>(string content) where T : new()
    {
        var apiResponse = JsonConvert.DeserializeObject<HangiKrediResponse>(content);
        if (apiResponse?.Status == "success")
        {
            return JsonConvert.DeserializeObject<T>(content) ?? new T();
        }
        else
        {
            apiResponse.Message = apiResponse.Data?.ToString() ?? apiResponse.Product?.ToString() ?? string.Empty;
            apiResponse.Data = null;
            return _mapper.Map<T>(apiResponse);
        }
    }
}

public class HangiKrediResponse
{
    public string Status { get; set; }
    public object? Data { get; set; }
    public object? Product { get; set; }
    public string? Message { get; set; }
}

