using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Features.Categories.Create;
using ClassifiedAds.API.Features.Categories.Delete;
using ClassifiedAds.API.Features.Categories.GetAll;
using ClassifiedAds.API.Features.Categories.GetById;
using ClassifiedAds.API.Features.Categories.PopularCategories;
using ClassifiedAds.API.Features.Categories.Search;
using ClassifiedAds.API.Features.Categories.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("categories")]
public class CategoryController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<GetAllCategoriesResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var request = new GetAllCategoriesRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // CMS Veri Tanımları
    [HttpGet, Route("search"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<SearchCategoriesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] SearchCategoriesRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("{categoryId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetCategoriesByParentIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid categoryId)
    {
        var request = new GetCategoriesByParentIdRequest(categoryId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpGet, Route("popular"), AllowAnonymous]
    [ProducesResponseType(typeof(PopularCategoriesResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPopular(CategoryType categoryType)
    {
        var request = new PopularCategoriesRequest(categoryType);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateCategoryResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] CreateCategoryRequest request)
    {
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetById), new { categoryId = response.Data?.Id }, response);
    }
    
    [HttpPut, Route("{categoryId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<UpdateCategoryResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(Guid categoryId, [FromForm] UpdateCategoryRequest request)
    {
        request.CategoryId = categoryId;
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetById), new { categoryId = response.Data?.Id }, response);
    }
    
    [HttpDelete, Route("{categoryId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid categoryId)
    {
        var deletedBy = User.GetUserId().ToString();
        var request = new DeleteCategoryRequest(categoryId, deletedBy);
        await sender.Send(request);
        return NoContent();
    }
}