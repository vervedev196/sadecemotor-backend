using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Features.MetadataForms.Create;
using ClassifiedAds.API.Features.MetadataForms.GetByCategoryId;
using ClassifiedAds.API.Features.MetadataForms.Search;
using ClassifiedAds.API.Features.MetadataForms.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("metadata_forms")]
public class MetadataFormController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route("{categoryId:guid}"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<List<GetMetadataFormsByCategoryIdResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMetadataForms(Guid categoryId, MetadataFormType formType, bool getWithoutAccountType = false)
    {
        var accountType = User.GetAccountType();
        var request = new GetMetadataFormsByCategoryIdRequest(categoryId, formType, accountType, getWithoutAccountType);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS
    [HttpGet, Route("search"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<SearchMetadataFormsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMetadataForms([FromQuery] SearchMetadataFormsRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route("{categoryId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<CreateMetadataFormResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(Guid categoryId, CreateMetadataFormRequest request)
    {
        request.CategoryId = categoryId;
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetMetadataForms), new { categoryId }, response);
    }


    [HttpPut, Route("{metadataFormId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid metadataFormId, UpdateMetadataFormsRequest request)
    {
        request.MetadataFormId = metadataFormId;
        await sender.Send(request);
        return NoContent();
    }
}