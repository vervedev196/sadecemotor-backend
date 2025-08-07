using Content.API.Features.BlogCategories.GetAll;
using Content.API.Features.BlogCategories.Update;
using Content.API.Features.BlogCategories.Create;
using Content.API.Features.BlogCategories.Delete;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("blog_categories")]
public class BlogCategoryController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetAllBlogCategoriesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var request = new GetAllBlogCategoriesRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }

    /*[HttpGet, Route("{brandId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetAllBrandsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid brandId)
    {
        var request = new GetBrandByIdRequest(brandId);
        var response = await sender.Send(request);
        return Ok(response);
    }*/

    [HttpPost, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(Response<CreateBlogCategoryResponse>), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Create(CreateBlogCategoryRequest request)
    {
        request.CreatedBy = "ali"; //User.GetEmailAddress();
        var response = await sender.Send(request);
        return NoContent(); //CreatedAtAction(nameof(GetById), new { brandId = response.Data.Id }, response);
    }

    [HttpPut, Route("{blogCategoryId:guid}"), AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid blogCategoryId, UpdateBlogCategoryRequest request)
    {
        request.BlogCategoryId = blogCategoryId;
        request.ModifiedBy = "ali"; //User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }

    [HttpDelete, Route("{blogCategoryId:guid}"), AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid blogCategoryId)
    {
        var request = new DeleteBlogCategoryRequest(blogCategoryId);
        await sender.Send(request);
        return NoContent();
    }
}