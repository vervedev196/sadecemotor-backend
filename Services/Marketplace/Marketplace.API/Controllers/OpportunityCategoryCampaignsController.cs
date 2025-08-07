using Microsoft.AspNetCore.Authorization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Extensions;
using Marketplace.API.Features.OpportunityCategoryCampaigns.Create;
using Marketplace.API.Features.OpportunityCategoryCampaigns.Delete;
using Marketplace.API.Features.OpportunityCategoryCampaigns.GetAll;
using Marketplace.API.Features.OpportunityCategoryCampaigns.GetBySlug;
using Marketplace.API.Features.OpportunityCategoryCampaigns.GetById;
using Marketplace.API.Features.OpportunityCategoryCampaigns.Update;
using Marketplace.API.Features.OpportunityCategoryCampaigns.Highlights;
using Marketplace.API.Features.OpportunityCategoryCampaigns.ChangeStatus;

namespace Marketplace.API.Controllers;

[ApiController, Route("opportunity_category_campaigns")]
public class OpportunityCategoryCampaignsController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<GetHighlightsOpportunityCategoryCampaignsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] GetHighlightsOpportunityCategoryCampaignsRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("list"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllOpportunityCategoryCampaignsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllOpportunityCategoryCampaignsRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{slug}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetOpportunityCategoryCampaignBySlugResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var request = new GetOpportunityCategoryCampaignBySlugRequest(slug);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{campaignId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<GetOpportunityCategoryCampaignByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid campaignId)
    {
        var request = new GetOpportunityCategoryCampaignByIdRequest(campaignId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateOpportunityCategoryCampaignResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] CreateOpportunityCategoryCampaignRequest request)
    {
        request.CreatedBy = User.GetUserId().ToString();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetById), new { campaignId = response.Data?.Id }, response);
    }

    [HttpPut, Route("{campaignId:guid}"), Authorize]
    [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid campaignId, [FromForm] UpdateOpportunityCategoryCampaignRequest request)
    {
        request.Id = campaignId;
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }

    [HttpDelete, Route("{campaignId:guid}"), Authorize]
    [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid campaignId)
    {
        var request = new DeleteOpportunityCategoryCampaignRequest(campaignId, User.GetUserId().ToString());
        await sender.Send(request);
        return NoContent();
    }

    // CMS Fırsat kategorileri kampanya listele status
    [HttpPut, Route("change-status/{campaignId:guid}"), Authorize]
    [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeStatus(Guid campaignId, ChangeStatusOpportunityCategoryCampaignRequest request)
    {
        request.Id = campaignId;
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }
}

