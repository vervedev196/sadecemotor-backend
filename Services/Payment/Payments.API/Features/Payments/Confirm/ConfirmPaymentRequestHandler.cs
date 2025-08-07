using MassTransit;
using MediatR;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Payments.API.Constants;
using Payments.API.Services.ParamPos;
using Payments.Data.Relational.Entities;
using Payments.Data.Relational.Enums;
using Payments.Data.Relational.Specifications.Payments;
using Payments.Data.Relational.Interfaces;
using SadeceMotor.Shared.Contracts.Payment;
using SadeceMotor.Shared.Enums;

namespace Payments.API.Features.Payments.Confirm;

public class ConfirmPaymentRequestHandler(
    IPaymentRepository paymentRepository,
    IAuditLogRepository auditLogRepository,
    IBus bus,
    IOptions<ParamPosAuth> paramPosAuth,
    IConfiguration configuration) : IRequestHandler<ConfirmPaymentRequest, ConfirmPaymentResponse>
{
    public async Task<ConfirmPaymentResponse> Handle(ConfirmPaymentRequest request, CancellationToken cancellationToken)
    {
        var environment = configuration.GetSection("ASPNETCORE_ENVIRONMENT").Value;

        var paymentId = Guid.Parse(request.OrderId);

        var log = new AuditLog(paymentId, AuditLogType.PaymentTransactionResult, null);
        log.AddResponse(JsonConvert.SerializeObject(request));
        auditLogRepository.Add(log);
        await auditLogRepository.SaveAsync(cancellationToken);

        var paymentSpecification = new GetPaymentByIdSpecification(paymentId, "Cart", "Cart.CartItems");
        var payment = paymentRepository.Get(paymentSpecification);

        if (request.MdStatus == null)
        {
            payment.SetResultInfo(request.MdStatus, $"Ödeme işlemi başarısız. {request.Md}");
            paymentRepository.Update(payment);
            await paymentRepository.SaveAsync(cancellationToken);
            return new ConfirmPaymentResponse
            {
                Success = false,
                RedirectUrl = $"{payment.ReturnUrl}?error=-10"
            };
        }

        var urlPath = $"paymentId={payment.PaymentId}";

        ConfirmPaymentResponse? response;
        List<string> successStatuses = ["1", "2", "3", "4"];
        if (!successStatuses.Contains(request.MdStatus))
        {
            List<string> systemErrorCodes = ["5", "6", " 7", "8"];
            var errorMessage = ErrorMessages.ConfirmPaymentFailed;
            if (systemErrorCodes.Contains(request.MdStatus))
            {
                errorMessage = ErrorMessages.ExceptionOnPayment;
            } 
            else if (request.MdStatus == "0")
            {
                errorMessage = ErrorMessages.ThreeDPaymentFailed;
            }
            payment.SetResultInfo(request.MdStatus, errorMessage);
            paymentRepository.Update(payment);
            await paymentRepository.SaveAsync(cancellationToken);
            response = new ConfirmPaymentResponse
            {
                ErrorMessage = errorMessage,
                RedirectUrl = $"{payment.ReturnUrl}?{urlPath}&error={request.MdStatus}"
            };
            return response;
        }

        var paymentStatus = environment == "Production"
            ? await ConfirmPayment(request, payment)
            : await ConfirmTestPayment(request, payment);
        paymentRepository.Update(payment);
        await paymentRepository.SaveAsync(cancellationToken);

        response = new ConfirmPaymentResponse
        {
            Success = paymentStatus,
            RedirectUrl = $"{payment.ReturnUrl}?{urlPath}"
        };

        if (!paymentStatus) return response;

        if (payment.TransactionType == TransactionType.AccountPackage)
        {
            await bus.Publish(new AccountPackagePaymentCompleted(payment.Cart.ModuleItemId, payment.CustomerId, payment.PaymentId, true, "Payment completed successfully"), cancellationToken);
        }

        await bus.Publish(
            new PaymentCompletedEvent(payment.PaymentId, payment.TransactionType, payment.Cart.ModuleItemId, payment.Cart.CartItems.Select(c => c.ItemId).ToList(),
                payment.Cart.CartItems.Where(w => w.ItemProductId != null).Select(c => c.ItemProductId.Value).ToList()), cancellationToken);

        return response;
    }

    private async Task<bool> ConfirmTestPayment(ConfirmPaymentRequest request, Payment payment)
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
            { "UCD_MD", request.Md },
            { "Islem_GUID", request.IslemGuid },
            { "Siparis_ID", request.OrderId }
        };

        var log = new AuditLog(payment.PaymentId, AuditLogType.ConfirmPayment, JsonConvert.SerializeObject(parameters));

        var paymentResult = await client.TP_WMD_PayAsync(security, paramPosAuth.Value.Guid, request.Md, request.IslemGuid, request.OrderId);
        if (string.IsNullOrEmpty(paymentResult.Dekont_ID))
        {
            // başarısız hata fırlat
            //Check İşlem hash
        }
        
        log.AddResponse(JsonConvert.SerializeObject(paymentResult));
        auditLogRepository.Add(log);
        await auditLogRepository.SaveAsync();

        var receiptId = long.Parse(paymentResult.Dekont_ID);
        var resultStatus = paymentResult.Sonuc > 0 && receiptId > 0;

        payment.SetReceiptId(receiptId.ToString());
        if (resultStatus)
            payment.MarkAsCompleted();
        payment.AddResponse(JsonConvert.SerializeObject(request));
        payment.SetResultInfo(paymentResult.Sonuc.ToString(), paymentResult.Sonuc_Ack);

        return resultStatus;
    }

    public async Task<bool> ConfirmPayment(ConfirmPaymentRequest request, Payment payment)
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
            { "UCD_MD", request.Md },
            { "Islem_GUID", request.IslemGuid },
            { "Siparis_ID", request.OrderId }
        };

        var log = new AuditLog(payment.PaymentId, AuditLogType.ConfirmPayment, JsonConvert.SerializeObject(parameters));
        
        var paymentResult = await client.TP_WMD_PayAsync(security, paramPosAuth.Value.Guid, request.Md, request.IslemGuid, request.OrderId);
        if (string.IsNullOrEmpty(paymentResult.Dekont_ID))
        {
            // başarısız hata fırlat
            //Check İşlem hash
        }
        log.AddResponse(JsonConvert.SerializeObject(paymentResult));
        auditLogRepository.Add(log);
        await auditLogRepository.SaveAsync();

        var receiptId = long.Parse(paymentResult.Dekont_ID);
        var resultStatus = paymentResult.Sonuc > 0 && receiptId > 0;

        payment.SetReceiptId(receiptId.ToString());
        if (resultStatus)
            payment.MarkAsCompleted();
        payment.SetResultInfo(paymentResult.Sonuc.ToString(), paymentResult.Sonuc_Ack);

        return resultStatus;
    }
}