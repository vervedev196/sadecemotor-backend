using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Features.BrandModels.Create;
using ClassifiedAds.API.Features.BrandModels.Delete;
using ClassifiedAds.API.Features.BrandModels.Search;
using ClassifiedAds.API.Features.BrandModels.GetById;
using ClassifiedAds.API.Features.BrandModels.PopularModels;
using ClassifiedAds.API.Features.BrandModels.Update;
using ClassifiedAds.API.Features.BrandModels.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("brand_models")]
public class BrandModelController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route("{brandId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetAllBrandModelsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(Guid brandId, bool onlyListingBrands = false)
    {
        var request = new GetAllBrandModelsRequest(brandId, onlyListingBrands);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("search"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<SearchBrandModelsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(Guid? brandId, string? searchTerm, int pageIndex, int pageSize)
    {
        var request = new SearchBrandModelsRequest(brandId, searchTerm, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("{brandModelId:guid}/details"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetBrandModelByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid brandModelId)
    {
        var request = new GetBrandModelByIdRequest(brandModelId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("popular"), AllowAnonymous]
    [ProducesResponseType(typeof(PopularModelsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPopular(CategoryType categoryType, Guid? brandId)
    {
        var request = new PopularModelsRequest(categoryType, brandId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route("{brandId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<CreateBrandModelResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(Guid brandId, [FromForm] CreateBrandModelRequest request)
    {
        request.BrandId = brandId;
        request.CreatedBy = User.GetFullName();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetById), new { brandModelId = response.Data?.Id }, response);
    }

    [HttpPut, Route("{brandModelId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<CreateBrandModelResponse>), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid brandModelId, [FromForm] UpdateBrandModelRequest request)
    {
        request.BranModelId = brandModelId;
        request.ModifiedBy = User.GetFullName();
        await sender.Send(request);
        return NoContent();
    }
    
    
    [HttpDelete, Route("{brandModelId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid brandModelId)
    {
        var deletedBy = User.GetUserId().ToString();
        var request = new DeleteBrandModelRequest(brandModelId, deletedBy);
        await sender.Send(request);
        return NoContent();
    }
}