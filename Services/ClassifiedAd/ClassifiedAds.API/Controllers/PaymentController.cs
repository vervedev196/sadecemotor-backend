using ClassifiedAds.API.Features.Payment.History;
using ClassifiedAds.API.Features.Payment.PaymentSummary;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("payment")]
public class PaymentController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route("history"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<List<GetPaymentHistoryResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHistory(int pageIndex, int pageSize)
    {
        var accountId = User.GetUserId();
        var request = new GetPaymentHistoryRequest
        {
            AccountId = accountId,
            PageSize = pageSize, 
            PageIndex = pageIndex
        };
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("summary"), Authorize]
    [ProducesResponseType(typeof(Response<PaymentSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary(Guid classifiedAdId)
    {
        var accountId = User.GetUserId();
        var request = new PaymentSummaryRequest(accountId, classifiedAdId);
        var response = await sender.Send(request);
        return Ok(response);
    }
}