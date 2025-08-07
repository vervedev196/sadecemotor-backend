using System.Globalization;
using System.Net;
using MediatR;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Payments.API.Constants;
using Payments.API.Exceptions;
using Payments.API.Services.ParamPos;
using Payments.Data.Relational.Entities;
using Payments.Data.Relational.Enums;
using Payments.Data.Relational.Interfaces;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace Payments.API.Features.Payments.CreateUrl;

public class CreateUrlRequestHandler(
    IPaymentRepository paymentRepository,
    ICartRepository cartRepository,
    ICartItemRepository cartItemRepository,
    IHttpContextAccessor contextAccessor,
    IOptions<ParamPosAuth> paramPosAuth,
    IContentApiServiceClient contentApiServiceClient,
    IAuditLogRepository auditLogRepository,
    IConfiguration configuration) : IRequestHandler<CreateUrlRequest, Response<CreateUrlResponse>>
{
    public async Task<Response<CreateUrlResponse>> Handle(CreateUrlRequest request, CancellationToken cancellationToken)
    {
        Guid cartId = Guid.Empty;
        decimal totalAmount = 0;

        switch (request.TransactionType)
        {
            case TransactionType.Listing:
                (cartId, totalAmount) =
                    await PrepareClassifiedAdPayment(request.AccountId, request.ItemId, cancellationToken);
                break;
            case TransactionType.AccountPackage:
                (cartId, totalAmount) =
                    await PrepareAccountPackagePayment(request.AccountId, request.ItemId, cancellationToken);
                break;
            case TransactionType.Course:
                (cartId, totalAmount) =
                    await PrepareCoursePayment(request.AccountId, request.ItemId, cancellationToken);
                break;
            default:
                throw new PaymentNotFoundException(ErrorMessages.PaymentNotFound);
        }

        if (totalAmount <= 0)
            throw new PaymentAmountCanNotBeZeroException(ErrorMessages.PaymentAmountCanNotBeZero);

        var payment = new Payment(request.AccountId, cartId, request.TransactionType, totalAmount, "TL",
            request.FullName, request.CardNumber, request.ExpMonth,
            request.ExpYear, request.ReturnUrl);
        paymentRepository.Add(payment);
        await paymentRepository.SaveAsync(cancellationToken);

        var environment = configuration.GetSection("ASPNETCORE_ENVIRONMENT").Value;
        var result = environment == "Production"
            ? await CreateHtml(request, cartId, totalAmount, payment)
            : await CreateHtmlForTesting(request, cartId, totalAmount, payment);

        await paymentRepository.SaveAsync(cancellationToken);

        var response = new Response<CreateUrlResponse>(result);
        return response;
    }

    private async Task<CreateUrlResponse> CreateHtmlForTesting(CreateUrlRequest request, Guid cartId, decimal totalAmount, Payment payment)
    {
        var client = new TurkPos_x0020_WS_x0020_TEST.TurkPosWSTESTSoapClient(TurkPos_x0020_WS_x0020_TEST.TurkPosWSTESTSoapClient.EndpointConfiguration.TurkPos_x0020_WS_x0020_TESTSoap);

        var security = new TurkPos_x0020_WS_x0020_TEST.ST_WS_Guvenlik
        {
            CLIENT_CODE = paramPosAuth.Value.Code,
            CLIENT_USERNAME = paramPosAuth.Value.Username,
            CLIENT_PASSWORD = paramPosAuth.Value.Password
        };

        var cultureTr = new CultureInfo("tr-TR");
        var amountStr = totalAmount.ToString("n2", cultureTr).Replace(".", "");
        var hashValue = await client.SHA2B64Async($"10738{paramPosAuth.Value.Guid}1{amountStr}{amountStr}{payment.PaymentId.ToString()}");

        var parameters = new Dictionary<string, object>
        {
            { "G", security },
            { "GUID", paramPosAuth.Value.Guid },
            { "KK_Sahibi", request.FullName },
            { "KK_No", $"{request.CardNumber?[..4]}********{request.CardNumber?[12..16]}" },
            { "KK_SK_Ay", request.ExpMonth },
            { "KK_SK_Yil", request.ExpYear },
            { "KK_CVC", request.Cvc },
            { "KK_Sahibi_GSM", string.Empty },
            { "Hata_URL", paramPosAuth.Value.RedirectUrl },
            { "Basarili_URL", paramPosAuth.Value.RedirectUrl },
            { "Siparis_ID", payment.PaymentId.ToString() },
            { "Siparis_Aciklama", string.Empty },
            { "Taksit", 1 },
            { "Islem_Tutar", amountStr },
            { "Toplam_Tutar", amountStr },
            { "Islem_Hash", hashValue },
            { "Islem_Guvenlik_Tip", "3D" },
            { "Islem_ID", cartId.ToString() },
            { "IPAdr", "1.1.1.1" },
            { "Ref_URL", request.ReturnUrl },
            { "Data1", string.Empty },
            { "Data2", string.Empty },
            { "Data3", string.Empty },
            { "Data4", string.Empty },
            { "Data5", string.Empty }
        };
        
        var log = new AuditLog(payment.PaymentId, AuditLogType.CreatePayment, JsonConvert.SerializeObject(parameters));
        auditLogRepository.Add(log);
        await auditLogRepository.SaveAsync();
        
        var posPayment = await client.TP_WMD_UCDAsync(
            G: security,
            GUID: paramPosAuth.Value.Guid,
            KK_Sahibi: request.FullName,
            KK_No: request.CardNumber,
            KK_SK_Ay: request.ExpMonth,
            KK_SK_Yil: request.ExpYear,
            KK_CVC: request.Cvc,
            KK_Sahibi_GSM: string.Empty,
            Hata_URL: paramPosAuth.Value.RedirectUrl,
            Basarili_URL: paramPosAuth.Value.RedirectUrl,
            Siparis_ID: payment.PaymentId.ToString(),
            Siparis_Aciklama: string.Empty,
            Taksit: 1,
            Islem_Tutar: amountStr,
            Toplam_Tutar: amountStr,
            Islem_Hash: hashValue,
            Islem_Guvenlik_Tip: "3D",
            Islem_ID: cartId.ToString(),
            IPAdr: "1.1.1.1", //GetRequestIP(), 
            Ref_URL: request.ReturnUrl,
            Data1: string.Empty,
            Data2: string.Empty,
            Data3: string.Empty,
            Data4: string.Empty,
            Data5: string.Empty
        );

        if (!string.IsNullOrWhiteSpace(posPayment.Sonuc) && posPayment.Sonuc != "1")
        {
            var errorMessage = posPayment.Sonuc_Str;
            throw new ServiceException(errorMessage);
        }

        var result = new CreateUrlResponse
        {
            HtmlBody = posPayment.UCD_HTML,
            CodeForHash = hashValue,
        };

        return result;
    }

    private async Task<CreateUrlResponse> CreateHtml(CreateUrlRequest request, Guid cartId, decimal totalAmount, Payment payment)
    {
        var client = new TurkPos_x0020_WS_x0020_PROD.TurkPosWSPRODSoapClient(TurkPos_x0020_WS_x0020_PROD.TurkPosWSPRODSoapClient.EndpointConfiguration.TurkPos_x0020_WS_x0020_PRODSoap);

        var security = new TurkPos_x0020_WS_x0020_PROD.ST_WS_Guvenlik
        {
            CLIENT_CODE = paramPosAuth.Value.Code,
            CLIENT_USERNAME = paramPosAuth.Value.Username,
            CLIENT_PASSWORD = paramPosAuth.Value.Password
        };

        var cultureTr = new CultureInfo("tr-TR");
        var amountStr = totalAmount.ToString("n2", cultureTr).Replace(".", "");
        var hashValue = await client.SHA2B64Async($"{paramPosAuth.Value.Code}{paramPosAuth.Value.Guid}1{amountStr}{amountStr}{payment.PaymentId.ToString()}");

        var parameters = new Dictionary<string, object>
        {
            { "G", security },
            { "GUID", paramPosAuth.Value.Guid },
            { "KK_Sahibi", request.FullName },
            { "KK_No", $"{request.CardNumber?[..4]}********{request.CardNumber?[12..16]}" },
            { "KK_SK_Ay", request.ExpMonth },
            { "KK_SK_Yil", request.ExpYear },
            { "KK_CVC", request.Cvc },
            { "KK_Sahibi_GSM", string.Empty },
            { "Hata_URL", paramPosAuth.Value.RedirectUrl },
            { "Basarili_URL", paramPosAuth.Value.RedirectUrl },
            { "Siparis_ID", payment.PaymentId.ToString() },
            { "Siparis_Aciklama", string.Empty },
            { "Taksit", 1 },
            { "Islem_Tutar", amountStr },
            { "Toplam_Tutar", amountStr },
            { "Islem_Hash", hashValue },
            { "Islem_Guvenlik_Tip", "3D" },
            { "Islem_ID", cartId.ToString() },
            { "IPAdr", "1.1.1.1" },
            { "Ref_URL", request.ReturnUrl },
            { "Data1", string.Empty },
            { "Data2", string.Empty },
            { "Data3", string.Empty },
            { "Data4", string.Empty },
            { "Data5", string.Empty }
        };
        
        var log = new AuditLog(payment.PaymentId, AuditLogType.CreatePayment, JsonConvert.SerializeObject(parameters));
        
        var posPayment = await client.TP_WMD_UCDAsync(
            G: security,
            GUID: paramPosAuth.Value.Guid,
            KK_Sahibi: request.FullName,
            KK_No: request.CardNumber,
            KK_SK_Ay: request.ExpMonth,
            KK_SK_Yil: request.ExpYear,
            KK_CVC: request.Cvc,
            KK_Sahibi_GSM: string.Empty,
            Hata_URL: paramPosAuth.Value.RedirectUrl,
            Basarili_URL: paramPosAuth.Value.RedirectUrl,
            Siparis_ID: payment.PaymentId.ToString(),
            Siparis_Aciklama: string.Empty,
            Taksit: 1,
            Islem_Tutar: amountStr,
            Toplam_Tutar: amountStr,
            Islem_Hash: hashValue,
            Islem_Guvenlik_Tip: "3D",
            Islem_ID: cartId.ToString(),
            IPAdr: GetRequestIP(), 
            Ref_URL: request.ReturnUrl,
            Data1: string.Empty,
            Data2: string.Empty,
            Data3: string.Empty,
            Data4: string.Empty,
            Data5: string.Empty
        );
        
        log.AddResponse(JsonConvert.SerializeObject(posPayment));
        auditLogRepository.Add(log);
        await auditLogRepository.SaveAsync();

        if (!string.IsNullOrWhiteSpace(posPayment.Sonuc) && posPayment.Sonuc != "1")
        {
            var errorMessage = posPayment.Sonuc_Str;
            throw new ServiceException(errorMessage);
        }

        var result = new CreateUrlResponse
        {
            HtmlBody = posPayment.UCD_HTML,
            CodeForHash = hashValue,
        };

        return result;
    }

    private async Task<(Guid cartId, decimal totalAmount)> PrepareClassifiedAdPayment(Guid accountId, Guid itemId,
        CancellationToken cancellationToken)
    {
        var cartId = Guid.NewGuid();
        var cartResponse =
            await ClassifiedAdGrpcClient.GetCartInfoByClassifiedId(itemId, cancellationToken: cancellationToken);
        var totalAmount = cartResponse.CartInfo.Sum(s => s.Amount);

        var cart = new Cart(cartId, accountId, TransactionType.Listing, itemId, totalAmount, "TL");
        cartRepository.Add(cart);
        var cartItems = cartResponse.CartInfo.Select(s =>
            new CartItem(cartId, Guid.Parse(s.ItemId), s.ItemProductId != null ? Guid.Parse(s.ItemProductId) : null, s.ItemName, s.Quantity, s.Amount, s.Currency)).ToList();
        cartItemRepository.AddRange(cartItems);
        await cartRepository.SaveAsync(cancellationToken);

        return (cartId, totalAmount);
    }

    private async Task<(Guid externalId, decimal totalAmount)> PrepareAccountPackagePayment(Guid accountId, Guid itemId,
        CancellationToken cancellationToken)
    {
        var cartId = Guid.NewGuid();
        var cartResponse =
            await IdentityGrpcClient.GetPaymentCartInfoForAccountPackage(accountId, itemId,
                cancellationToken: cancellationToken);
        var totalAmount = cartResponse.CartInfo.Sum(s => s.Amount);

        var cart = new Cart(cartId, accountId, TransactionType.AccountPackage, itemId, totalAmount, "TL");
        cartRepository.Add(cart);
        var cartItems = cartResponse.CartInfo.Select(s =>
            new CartItem(cartId, Guid.Parse(s.ItemId), !string.IsNullOrWhiteSpace(s.ItemProductId) ? Guid.Parse(s.ItemProductId) : null, s.ItemName, s.Quantity, s.Amount, s.Currency)).ToList();
        cartItemRepository.AddRange(cartItems);
        await cartRepository.SaveAsync(cancellationToken);

        return (cartId, totalAmount);
    }

    private async Task<(Guid externalId, decimal totalAmount)> PrepareCoursePayment(Guid accountId, Guid itemId,
        CancellationToken cancellationToken)
    {
        var cartId = Guid.NewGuid();
        var courseResponse =
            await contentApiServiceClient.CreateCourseAccountAsync(accountId, itemId);

        if(courseResponse.HttpStatus != HttpStatusCode.OK)
            throw new ServiceException(courseResponse.Response.Errors.FirstOrDefault() ?? "Course payment activation failed.");
        
        var cart = new Cart(cartId, courseResponse.Response.Data.AccountId, TransactionType.Course, courseResponse.Response.Data.CourseId, courseResponse.Response.Data.Price, courseResponse.Response.Data.Currency);
        cartRepository.Add(cart);
        List<CartItem> cartItems =
        [
            new CartItem(cartId, courseResponse.Response.Data.CourseId, courseResponse.Response.Data.CourseId, courseResponse.Response.Data.CourseName, 1, courseResponse.Response.Data.Price,
                courseResponse.Response.Data.Currency)
        ];
        cartItemRepository.AddRange(cartItems);
        await cartRepository.SaveAsync(cancellationToken);

        return (cartId, courseResponse.Response.Data.Price);
    }

    private string GetRequestIP(bool tryUseXForwardHeader = true)
    {
        string ip = null;

        // todo support new "Forwarded" header (2014) https://en.wikipedia.org/wiki/X-Forwarded-For

        // X-Forwarded-For (csv list):  Using the First entry in the list seems to work
        // for 99% of cases however it has been suggested that a better (although tedious)
        // approach might be to read each IP from right to left and use the first public IP.
        // http://stackoverflow.com/a/43554000/538763
        //
        if (tryUseXForwardHeader)
            ip = SplitCsv(GetHeaderValueAs<string>("X-Forwarded-For")).FirstOrDefault();

        // RemoteIpAddress is always null in DNX RC1 Update1 (bug).
        if (IsNullOrWhitespace(ip) && contextAccessor.HttpContext?.Connection?.RemoteIpAddress != null)
            ip = contextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();

        if (IsNullOrWhitespace(ip))
            ip = GetHeaderValueAs<string>("REMOTE_ADDR");

        // _httpContextAccessor.HttpContext?.Request?.Host this is the local host.

        //if (IsNullOrWhitespace(ip))
        //    throw new Exception("Unable to determine caller's IP.");

        return ip;
    }

    private T GetHeaderValueAs<T>(string headerName)
    {
        StringValues values;

        if (contextAccessor.HttpContext?.Request?.Headers?.TryGetValue(headerName, out values) ?? false)
        {
            string rawValues = values.ToString(); // writes out as Csv when there are multiple.

            if (!IsNullOrWhitespace(rawValues))
                return (T)Convert.ChangeType(values.ToString(), typeof(T));
        }

        return default(T);
    }

    private static List<string> SplitCsv(string csvList, bool nullOrWhitespaceInputReturnsNull = false)
    {
        if (string.IsNullOrWhiteSpace(csvList))
            return nullOrWhitespaceInputReturnsNull ? null : new List<string>();

        return csvList
            .TrimEnd(',')
            .Split(',')
            .AsEnumerable<string>()
            .Select(s => s.Trim())
            .ToList();
    }

    private static bool IsNullOrWhitespace(string s)
    {
        return String.IsNullOrWhiteSpace(s);
    }
}