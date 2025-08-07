using Microsoft.AspNetCore.Authorization;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;
using Marketplace.API.Features.OpportunityCategories.Create;
using Marketplace.API.Features.OpportunityCategories.Update;
using SadeceMotor.Shared.Extensions;
using Marketplace.API.Features.OpportunityCategories.Delete;
using Marketplace.API.Features.OpportunityCategories.GetById;
using Marketplace.API.Features.OpportunityCategories.Highlights;
using Marketplace.API.Features.OpportunityCategories.GetBySlug;
using Marketplace.API.Features.OpportunityCategories.GetAll;
using Marketplace.API.Features.OpportunityCategories.ChangeStatus;
using Marketplace.API.Features.OpportunityCategories.GetSubCategory;
using Marketplace.API.Features.OpportunityCategories.GetSubCategoryBySlug;

namespace Marketplace.API.Controllers;

[ApiController, Route("opportunity_categories")]
public class OpportunityCategoriesController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<GetHighlightsOpportunityCategoriesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] GetHighlightsOpportunityCategoriesRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS Fırsat kategorileri listele
    [HttpGet, Route("list"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllOpportunityCategoriesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllOpportunityCategoriesRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{slug}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetOpportunityCategoryBySlugResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var request = new GetOpportunityCategoryBySlugRequest(slug);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{opportunityCategoryId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<GetOpportunityCategoryByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid opportunityCategoryId)
    {
        var request = new GetOpportunityCategoryByIdRequest(opportunityCategoryId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("GetSubCategories/{opportunityCategoryId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<GetSubCategoriesResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubCategories(Guid opportunityCategoryId)
    {
        var request = new GetSubCategoriesRequest(opportunityCategoryId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("GetSubCategoriesBySlug/{slug}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<GetSubCategoriesBySlugResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubCategoriesBySlug(string slug)
    {
        var request = new GetSubCategoriesBySlugRequest(slug);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateOpportunityCategoryResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] CreateOpportunityCategoryRequest request)
    {
        request.CreatedBy = User.GetUserId().ToString();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetById), new { opportunityCategoryId = response.Data?.Id }, response);
    }

    [HttpPut, Route("{opportunityCategoryId:guid}"), Authorize]
    [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid opportunityCategoryId, [FromForm] UpdateOpportunityCategoryRequest request)
    {
        request.OpportunityCategoryId = opportunityCategoryId;
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }

    [HttpDelete, Route("{opportunityCategoryId:guid}"), Authorize]
    [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid opportunityCategoryId)
    {
        var request = new DeleteOpportunityCategoryRequest(opportunityCategoryId, User.GetUserId().ToString());
        await sender.Send(request);
        return NoContent();
    }

    [HttpPut, Route("change-status/{opportunityCategoryId:guid}"), Authorize]
    [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeStatus(Guid opportunityCategoryId, ChangeStatusOpportunityCategoryRequest request)
    {
        request.OpportunityCategoryId = opportunityCategoryId;
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }
}

