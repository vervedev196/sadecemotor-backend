using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payments.API.Features.Aytemiz.AytemizCallback;
using Payments.API.Features.Aytemiz.CancelPaymentCode;
using Payments.API.Features.Aytemiz.CheckPayment;
using Payments.API.Features.Aytemiz.ListPaymentCode;
using Payments.API.Features.Aytemiz.ListPaymentCodeFilters;
using Payments.API.Features.Aytemiz.MakePayment;
using Payments.API.Features.Aytemiz.QueryCard;
using Payments.API.Features.Aytemiz.SessionToken;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Payments.API.Controllers;

[ApiController, Route("aytemiz")]
public class AytemizController(ISender sender) : ControllerBase
{
    [HttpGet("session_token")]
    [Obsolete]
    public async Task<IActionResult> session_token()
    {
        var accountId = User.GetUserId();
        var request = new AytemizSessionTokenRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet("query_card"), Authorize]
    [ProducesResponseType(typeof(Response<AytemizQueryCardResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> QueryCard()
    {
        var accountId = User.GetUserId();
        var request = new AytemizQueryCardRequest(accountId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost("make_payment"), Authorize]
    [ProducesResponseType(StatusCodes.Status301MovedPermanently)]
    public async Task<IActionResult> MakePayment(AytemizMakePaymentRequest request)
    {
        var accountId = User.GetUserId();
        request.AccountId = accountId;
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet("payment-history-types")]
    [ProducesResponseType(typeof(ListPaymentCodeFiltersResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> PaymentHistoryTypes()
    {
        var response = await sender.Send(new ListPaymentCodeFiltersRequest());
        return Ok(response);
    }
    
    [HttpGet("payment-history/{filter}"), Authorize]
    [ProducesResponseType(typeof(Response<ListPaymentCodeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> PaymentHistory(ListPaymentCodeFilters filter)
    {
        var accountId = User.GetUserId();
        var response = await sender.Send(new ListPaymentCodeRequest(accountId, filter));
        return Ok(response);
    }

    [HttpPost("cancel-code"), Authorize]
    [ProducesResponseType(typeof(Response<CancelPaymentCodeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CancelCode(CancelPaymentCodeRequest request)
    {
        request.AccountId = User.GetUserId();
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPost("check-payment"), Authorize]
    [ProducesResponseType(typeof(Response<AytemizCheckPaymentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckPayment(AytemizCheckPaymentRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost("confirm"), AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status301MovedPermanently)]
    public async Task<IActionResult> Confirm(
        [FromForm] string merchantPaymentId,
        [FromForm] string apiMerchantId,
        [FromForm] string paymentSystem,
        [FromForm] string paymentSystemType,
        [FromForm] string paymentSystemEftCode,
        [FromForm] string pgTranDate,
        [FromForm] string pgTranId,
        [FromForm] string pgTranRefId,
        [FromForm] string pgOrderId,
        [FromForm] string pgTranApprCode,
        [FromForm] string customerId,
        [FromForm] decimal amount,
        [FromForm] decimal finalAmount,
        [FromForm] decimal installment,
        [FromForm] string sessionToken,
        [FromForm] string bySavedCard,
        [FromForm] string nameOnCard,
        [FromForm] string random,
        [FromForm] string SD_SHA512,
        [FromForm] string sdSha512,
        [FromForm] string? pgTranErrorText,
        [FromForm] string? pgTranErrorCode,
        [FromForm] string? errorCode,
        [FromForm] string responseCode,
        [FromForm] string responseMsg,
        [FromForm] string bankResponseExtras,
        [FromForm] string merchant,
        [FromForm] string transactionType,
        [FromForm] string orderItems)
    {
        var request = new AytemizCallbackRequest(merchantPaymentId, apiMerchantId, paymentSystem, paymentSystemType,
            paymentSystemEftCode, pgTranDate, pgTranId, pgTranRefId, pgOrderId, pgTranApprCode, customerId, amount,
            finalAmount, installment,
            sessionToken, bySavedCard, nameOnCard, random, SD_SHA512, sdSha512, pgTranErrorText, pgTranErrorCode,
            errorCode, responseCode, responseMsg, bankResponseExtras, merchant, transactionType, orderItems);
        
        var response = await sender.Send(request);
        return RedirectPermanent(response.RedirectUrl);
    }
}