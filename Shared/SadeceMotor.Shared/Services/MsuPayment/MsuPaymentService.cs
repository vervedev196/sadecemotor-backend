using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services.MsuPayment.RequestModels;
using SadeceMotor.Shared.Services.MsuPayment.ResponseModels;
using SadeceMotor.Shared.Services.ServiceBase;

namespace SadeceMotor.Shared.Services.MsuPayment;


public interface IMsuPaymentService
{
    Task<Response<QueryCardResponse>> QueryCard(QueryCardRequest request);
    Task<Response<SessionTokenResponse>> SessionToken(SessionTokenRequest request);
    Task<Response<string>> PreAuthWithNewCard(PreAuthWithNewCardRequest request);
    Task<Response<string>> PreAuthWithSavedCard(PreAuthWithSavedCardRequest request);
    Task<Response<EWalletAddCardResponse>> EWalletAddCard(EWalletAddCardRequest request);
}

public class MsuPaymentService(
    IHttpClientFactory httpClient,
    IExternalCommunicationLogger<MsuPaymentService> externalCommunicationLogger,
    IConfiguration configuration,
    IOptions<MsuPaymentServiceConfig> config,
    IHttpContextAccessor httpContextAccessor)
    : RestRequestBaseHandler<MsuPaymentService>(httpClient, externalCommunicationLogger, configuration,
        httpContextAccessor.HttpContext?.RequestAborted ?? default), IMsuPaymentService
{
    private readonly MsuPaymentServiceConfig _config = config.Value;
    protected override string BaseUrl => _config.Url;
    protected override bool LogRequest => _config.LogRequest;


    public async Task<Response<QueryCardResponse>> QueryCard(QueryCardRequest request)
    {
        request.SetMerchant(_config.Merchant,_config.MerchantUser,_config.MerchantPassword);
        var formData = request.GetRequestModel();
        
        var result = await PostFormDataAsync<QueryCardResponse>("https://merchantsafeunipay.com/msu/api/v2/", formData);

        return result;
    }

    public async Task<Response<SessionTokenResponse>> SessionToken(SessionTokenRequest request)
    {
        request.SetMerchant(_config.MerchantUser,_config.MerchantPassword,_config.Merchant);
        var formData = request.GetRequestModel();
        
        var result = await PostFormDataAsync<SessionTokenResponse>(string.Empty, formData);

        return result;
    }

    public async Task<Response<string>> PreAuthWithNewCard(PreAuthWithNewCardRequest request)
    {
        request.SetMerchant(_config.MerchantUser,_config.MerchantPassword,_config.Merchant);
        var formData = request.GetRequestModel();
        
        var result = await PostFormDataAsync($"post/preauth3d/{request.SessionToken}" , formData);

        return result;
    }

    public async Task<Response<string>> PreAuthWithSavedCard(PreAuthWithSavedCardRequest request)
    {
        request.SetMerchant(_config.MerchantUser,_config.MerchantPassword,_config.Merchant);
        var formData = request.GetRequestModel();
        
        var result = await PostFormDataAsync($"post/preauth3d/{request.SessionToken}", formData);

        return result;
    }

    public async Task<Response<EWalletAddCardResponse>> EWalletAddCard(EWalletAddCardRequest request)
    {
        request.SetMerchant(_config.MerchantUser,_config.MerchantPassword,_config.Merchant);
        var formData = request.GetRequestModel();
        
        var result = await PostFormDataAsync<EWalletAddCardResponse>(string.Empty, formData);

        return result;
    }
}