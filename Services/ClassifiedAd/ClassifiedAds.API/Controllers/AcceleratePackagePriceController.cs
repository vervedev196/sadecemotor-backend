using ClassifiedAds.API.Features.AcceleratePackagePrices.GetAll;
using ClassifiedAds.API.Features.AcceleratePackagePrices.GetByClassifiedAd;
using ClassifiedAds.API.Features.AcceleratePackagePrices.Update;
using ClassifiedAds.API.Features.Brands.GetByCategoryId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("accelerate_price")]
public class AcceleratePackagePriceController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route("{categoryId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<GetAllAcceleratePackagePricesResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(Guid categoryId)
    {
        var request = new GetAllAcceleratePackagePricesRequest(categoryId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpGet, Route("listing/{classifiedAdId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<List<GetByClassifiedAdIdResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByClassifiedAd(Guid classifiedAdId)
    {
        var accountId = User.GetUserId();
        var request = new GetByClassifiedAdIdRequest(accountId, classifiedAdId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    
    [HttpPut, Route("{acceleratePriceId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid acceleratePriceId, UpdateAcceleratePackagePriceRequest request)
    {
        request.AcceleratePackagePriceId = acceleratePriceId;
        request.ModifiedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }
}