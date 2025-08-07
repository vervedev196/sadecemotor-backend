
using ClassifiedAds.API.Features.External.CreateClassifiedAd;
using ClassifiedAds.API.Features.External.CreateClassifiedAdMedias;
using ClassifiedAds.API.Features.External.GetClassifiedAdById;
using ClassifiedAds.API.Features.External.GetClassifiedAds;
using ClassifiedAds.API.Features.External.UpdateClassifiedAd;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("external")]
public class ExternalController(ISender sender) : ControllerBase
{
    [HttpGet, Route("listing/{classifiedAdId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<ExternalGetClassifiedAdByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(Guid classifiedAdId)
    {
        var request = new ExternalGetClassifiedAdByIdRequest(classifiedAdId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("listings"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<ExternalGetClassifiedAdsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(string email, int pageIndex, int pageSize)
    {
        var request = new ExternalGetClassifiedAdsRequest();
        request.Email = email;
        request.PageIndex = pageIndex;
        request.PageSize = pageSize;
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPost, Route("listing"), Authorize]
    [ProducesResponseType(typeof(Response<ExternalCreateClassifiedAdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create(ExternalCreateClassifiedAdRequest request)
    {
        request.CreatedBy = User.GetUserId().ToString();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(Create), new { listingId = response.Data?.Id }, response);
    }
    
    [HttpPut, Route("listing/{classifiedAdId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid classifiedAdId, ExternalUpdateClassifiedAdRequest request)
    {
        request.Id = classifiedAdId;
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }

    [RequestSizeLimit(600_000_000), RequestFormLimits(MultipartBodyLengthLimit = 600_000_000)]
    [HttpPost, Route("listing-media/{classifiedAdId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<ExternalCreateClassifiedAdMediasResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateMedia(Guid classifiedAdId, [FromForm] ExternalCreateClassifiedAdMediasRequest request)
    {
        request.ClassifiedAdId = classifiedAdId;
        var response = await sender.Send(request);
        return Ok(response);
    }
}