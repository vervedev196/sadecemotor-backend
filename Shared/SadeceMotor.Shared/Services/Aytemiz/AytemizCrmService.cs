using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services.Aytemiz.RequestModels;
using SadeceMotor.Shared.Services.Aytemiz.ResponseModels;
using SadeceMotor.Shared.Services.ServiceBase;

namespace SadeceMotor.Shared.Services.Aytemiz;

public interface IAytemizCrmService
{
    Task<Response<GetMobilePaymentCustomerResponse>> GetMobilePaymentCustomer(string mobileNumber);
    Task<Response<CreateMobilePaymentCustomerResponse>> CreateMobilePaymentCustomer(CreateMobilePaymentCustomer request);
    Task<Response<GetCityAndCountyListResponse>> GetCityAndCountyList(GetCityAndCountyListRequest request);
    Task<Response<GenerateMobilePaymentCodeResponse>> GenerateMobilePaymentCode(GenerateMobilePaymentCodeRequest request);
    Task<Response<ListMobilePaymentCodesResponse>> ListMobilePaymentCodes(ListMobilePaymentCodesRequest request);
    Task<Response<CancelMobilePaymentCodeResponse>> CancelMobilePaymentCode(CancelMobilePaymentCodeRequest request);
}

public class AytemizCrmService : RestRequestBaseHandler<AytemizCrmService>, IAytemizCrmService
{
    private readonly AytemizServiceConfig _aytemizServiceConfig;
    private readonly AytemizAuthConfig _aytemizAuthConfig;

    public AytemizCrmService(IHttpClientFactory httpClientFactory,
        IExternalCommunicationLogger<AytemizCrmService> externalCommunicationLogger,
        IConfiguration configuration, IOptions<AytemizServiceConfig> aytemizServiceConfig, IOptions<AytemizAuthConfig> aytemizAuthConfig,IHttpContextAccessor httpContextAccessor) : base(httpClientFactory, externalCommunicationLogger, configuration, httpContextAccessor.HttpContext?.RequestAborted ?? default)
    {
        _aytemizServiceConfig = aytemizServiceConfig.Value;
        _aytemizAuthConfig = aytemizAuthConfig.Value;
    }

    protected override string BaseUrl => _aytemizServiceConfig.Url;
    protected override bool LogRequest => _aytemizServiceConfig.LogRequest;


    public async Task<Response<GetMobilePaymentCustomerResponse>> GetMobilePaymentCustomer(string mobileNumber)
    {
        var request = new GetMobilePaymentCustomerRequest(mobileNumber);
        ObjectExtensions.CopyProperties(_aytemizAuthConfig,request);

        var result = await PostJsonAsync<GetMobilePaymentCustomerRequest,GetMobilePaymentCustomerResponse>("/ContentServicesV2/MobilePaymentGatewayService.svc/GetMobilePaymentCustomer", request);
        
        return result;
    }
    
    public async Task<Response<CreateMobilePaymentCustomerResponse>> CreateMobilePaymentCustomer(CreateMobilePaymentCustomer request)
    {
        ObjectExtensions.CopyProperties(_aytemizAuthConfig,request);

        var result = await PostJsonAsync<CreateMobilePaymentCustomer,CreateMobilePaymentCustomerResponse>("/ContentServicesV2/MobilePaymentGatewayService.svc/CreateMobilePaymentCustomer", request);
        
        return result;
    }
    
    public async Task<Response<GetCityAndCountyListResponse>> GetCityAndCountyList(GetCityAndCountyListRequest request)
    {
        ObjectExtensions.CopyProperties(_aytemizAuthConfig,request);

        var result = await PostJsonAsync<GetCityAndCountyListRequest,GetCityAndCountyListResponse>("ContentServicesV2/MobilePaymentGatewayService.svc/GetCityAndCountyList", request);
        
        return result;
    }
    
    public async Task<Response<GenerateMobilePaymentCodeResponse>> GenerateMobilePaymentCode(GenerateMobilePaymentCodeRequest request)
    {
        ObjectExtensions.CopyProperties(_aytemizAuthConfig,request);

        var result = await PostJsonAsync<GenerateMobilePaymentCodeRequest,GenerateMobilePaymentCodeResponse>("/ContentServicesV2/MobilePaymentGatewayService.svc/GenerateMobilePaymentCode", request);
        
        return result;
    }
    
    public async Task<Response<ListMobilePaymentCodesResponse>> ListMobilePaymentCodes(ListMobilePaymentCodesRequest request)
    {
        ObjectExtensions.CopyProperties(_aytemizAuthConfig,request);

        var result = await PostJsonAsync<ListMobilePaymentCodesRequest,ListMobilePaymentCodesResponse>("/ContentServicesV2/MobilePaymentGatewayService.svc/ListMobilePaymentCodes", request);
        
        return result;
    }

    public async Task<Response<CancelMobilePaymentCodeResponse>> CancelMobilePaymentCode(CancelMobilePaymentCodeRequest request)
    {
        ObjectExtensions.CopyProperties(_aytemizAuthConfig,request);

        var result = await PostJsonAsync<CancelMobilePaymentCodeRequest,CancelMobilePaymentCodeResponse>("/ContentServicesV2/MobilePaymentGatewayService.svc/CancelMobilePaymentCode", request);
        
        return result;
    }
    
}