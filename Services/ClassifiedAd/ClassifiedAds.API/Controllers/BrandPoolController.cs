using ClassifiedAds.API.Features.BrandPools.Approve;
using ClassifiedAds.API.Features.BrandPools.GetByClassifiedAdId;
using ClassifiedAds.API.Features.BrandPools.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("brand_pools"), Authorize]
public class BrandPoolController(ISender sender) : Controller
{
    [HttpGet, Route("{listingId:guid}")]
    [ProducesResponseType(typeof(Response<GetBrandPoolByClassifiedAdIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBrandPools(Guid listingId)
    {
        var request = new GetBrandPoolByClassifiedAdIdRequest(listingId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPut, Route("{brandPoolId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid brandPoolId, UpdateBrandPoolRequest request)
    {
        request.Id = brandPoolId;
        await sender.Send(request);
        return NoContent();
    }

    [HttpPut, Route("{brandPoolId:guid}/approve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Approve(Guid brandPoolId)
    {
        var approvedBy = User.GetFullName();
        var request = new ApproveBrandPoolRequest(brandPoolId, approvedBy);
        await sender.Send(request);
        return NoContent();
    }
}