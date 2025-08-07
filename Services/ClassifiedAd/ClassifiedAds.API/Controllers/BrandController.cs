using ClassifiedAds.API.Features.Brands.Create;
using ClassifiedAds.API.Features.Brands.Delete;
using ClassifiedAds.API.Features.Brands.GetAll;
using ClassifiedAds.API.Features.Brands.GetByCategoryId;
using ClassifiedAds.API.Features.Brands.GetById;
using ClassifiedAds.API.Features.Brands.GetFeatured;
using ClassifiedAds.API.Features.Brands.Update;
using ClassifiedAds.API.Features.Brands.UpdateFeaturedOrder;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("brands")]
public class BrandController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route("{categoryId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<GetBrandsByCategoryIdRequest>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCategoryId(Guid categoryId, bool onlyListingBrands = false)
    {
        var request = new GetBrandsByCategoryIdRequest(categoryId, onlyListingBrands);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("featured/{categoryId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<GetBrandsByCategoryIdRequest>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFeatured(Guid categoryId)
    {
        var request = new GetFeaturedBrandsRequest(categoryId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("detail/{brandId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetBrandByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid brandId)
    {
        var request = new GetBrandByIdRequest(brandId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateBrandResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] CreateBrandRequest request)
    {
        request.CreatedBy = User.GetEmailAddress();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetById), new { brandId = response.Data?.Id }, response);
    }

    [HttpPut, Route("{brandId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid brandId, [FromForm] UpdateBrandRequest request)
    {
        request.BrandId = brandId;
        request.ModifiedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }

    [HttpPut, Route("featured/{brandId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateFeatured(Guid brandId, [FromForm] UpdateFeaturedOrderBrandRequest request)
    {
        request.BrandId = brandId;
        request.ModifiedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }

    [HttpDelete, Route("{brandId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid brandId)
    {
        var deletedBy = User.GetUserId().ToString();
        var request = new DeleteBrandRequest(brandId, deletedBy);
        await sender.Send(request);
        return NoContent();
    }

    [HttpGet, Route("search"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllBrandsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(string searchTerm, int pageIndex, int pageSize)
    {
        var request = new GetAllBrandsRequest(searchTerm, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }
}