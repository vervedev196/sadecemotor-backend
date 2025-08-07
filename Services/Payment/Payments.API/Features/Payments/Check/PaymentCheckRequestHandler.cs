using MediatR;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Payments.API.Constants;
using Payments.API.Exceptions;
using Payments.API.Services.ParamPos;
using Payments.Data.Relational.Entities;
using Payments.Data.Relational.Enums;
using Payments.Data.Relational.Specifications.Payments;
using Payments.Data.Relational.Interfaces;
using SadeceMotor.Shared.Models;

namespace Payments.API.Features.Payments.Check;

public class PaymentCheckRequestHandler(
    IPaymentRepository paymentRepository,
    IOptions<ParamPosAuth> paramPosAuth,
    IAuditLogRepository auditLogRepository,
    IConfiguration configuration)
    : IRequestHandler<PaymentCheckRequest, Response<PaymentCheckResponse>>
{
    public async Task<Response<PaymentCheckResponse>> Handle(PaymentCheckRequest request, CancellationToken cancellationToken)
    {
        var paymentSpecification = new GetPaymentByIdSpecification(request.PaymentId.Value);
        var payment = paymentRepository.Get(paymentSpecification);
        if (payment == null)
        {
            throw new PaymentNotFoundException(ErrorMessages.PaymentNotFound);
        }

        var environment = configuration.GetSection("ASPNETCORE_ENVIRONMENT").Value;
        var result = environment == "Production"
            ? await CheckPaymentStatus(payment)
            : await CheckTestPaymentStatus(payment);

        var response = new Response<PaymentCheckResponse>(result);
        return response;
    }

    private async Task<PaymentCheckResponse> CheckTestPaymentStatus(Payment payment)
    {
        var client = new TurkPos_x0020_WS_x0020_TEST.TurkPosWSTESTSoapClient(TurkPos_x0020_WS_x0020_TEST.TurkPosWSTESTSoapClient.EndpointConfiguration.TurkPos_x0020_WS_x0020_TESTSoap);
        var security = new TurkPos_x0020_WS_x0020_TEST.ST_WS_Guvenlik
        {
            CLIENT_CODE = paramPosAuth.Value.Code,
            CLIENT_USERNAME = paramPosAuth.Value.Username,
            CLIENT_PASSWORD = paramPosAuth.Value.Password
        };

        var parameters = new Dictionary<string, object>
        {
            { "G", security },
            { "GUID", paramPosAuth.Value.Guid },
            { "Dekont_ID", payment.ReceiptId },
            { "Siparis_ID", payment.PaymentId.ToString() },
            { "Islem_ID", payment.CartId.ToString() }
        };
        
        var log = new AuditLog(payment.PaymentId, AuditLogType.CheckPayment, JsonConvert.SerializeObject(parameters));
        
        var posPaymentResult = await client.TP_Islem_Sorgulama4Async(security, paramPosAuth.Value.Guid, payment.ReceiptId, payment.PaymentId.ToString(), payment.CartId.ToString());
        
        log.AddResponse(JsonConvert.SerializeObject(posPaymentResult));
        await auditLogRepository.SaveAsync();
        
        List<string> successStatuses = ["1", "2", "3", "4"];
        List<string> systemErrorCodes = ["5", "6", " 7", "8"];
        var result = new PaymentCheckResponse
        {
            Description = payment.ResultDescription ?? posPaymentResult.Sonuc_Str,
            PaymentStatus = payment.ResultCode != null ? successStatuses.Contains(payment.ResultCode) : successStatuses.Contains(posPaymentResult.Sonuc)
        };

        if (!result.PaymentStatus)
        {
            var errorDescription = payment.ResultDescription ?? posPaymentResult.Sonuc_Str;
            if(posPaymentResult.Sonuc == "0")
            {
                errorDescription = ErrorMessages.ThreeDPaymentFailed;
            }
            else if(systemErrorCodes.Contains(posPaymentResult.Sonuc))
            {
                errorDescription = ErrorMessages.ExceptionOnPayment;
            }
            else
            {
                errorDescription = ErrorMessages.ExceptionOnPayment;
            }
            throw new PaymentFailedException(errorDescription);
        }

        return result;
    }

    private async Task<PaymentCheckResponse> CheckPaymentStatus(Payment payment)
    {
        var client = new TurkPos_x0020_WS_x0020_PROD.TurkPosWSPRODSoapClient(TurkPos_x0020_WS_x0020_PROD.TurkPosWSPRODSoapClient.EndpointConfiguration.TurkPos_x0020_WS_x0020_PRODSoap);
        var security = new TurkPos_x0020_WS_x0020_PROD.ST_WS_Guvenlik
        {
            CLIENT_CODE = paramPosAuth.Value.Code,
            CLIENT_USERNAME = paramPosAuth.Value.Username,
            CLIENT_PASSWORD = paramPosAuth.Value.Password
        };
        
        var parameters = new Dictionary<string, object>
        {
            { "G", security },
            { "GUID", paramPosAuth.Value.Guid },
            { "Dekont_ID", payment.ReceiptId },
            { "Siparis_ID", payment.PaymentId.ToString() },
            { "Islem_ID", payment.CartId.ToString() }
        };
        
        var log = new AuditLog(payment.PaymentId, AuditLogType.CheckPayment, JsonConvert.SerializeObject(parameters));
        
        var posPaymentResult = await client.TP_Islem_Sorgulama4Async(security, paramPosAuth.Value.Guid, payment.ReceiptId, payment.PaymentId.ToString(), payment.CartId.ToString());
        
        log.AddResponse(JsonConvert.SerializeObject(posPaymentResult));
        await auditLogRepository.SaveAsync();
        
        List<string> successStatuses = ["1", "2", "3", "4"];
        var result = new PaymentCheckResponse
        {
            Description = payment.ResultDescription ?? posPaymentResult.Sonuc_Str,
            PaymentStatus = payment.ResultCode != null ? successStatuses.Contains(payment.ResultCode) : successStatuses.Contains(posPaymentResult.Sonuc)
        };

        if (!result.PaymentStatus)
        {
            throw new PaymentFailedException(result.Description);
        }

        return result;
    }
}