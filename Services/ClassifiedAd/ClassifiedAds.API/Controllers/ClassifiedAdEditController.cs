using ClassifiedAds.API.Features.ClassifiedAdEdits.Approve;
using ClassifiedAds.API.Features.ClassifiedAdEdits.Detail;
using ClassifiedAds.API.Features.ClassifiedAdEdits.GetById;
using ClassifiedAds.API.Features.ClassifiedAdEdits.Search;
using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("listing_edit")]
public class ClassifiedAdEditController(ISender sender) : ControllerBase
{
    // CMS
    [HttpGet, Route(""), Authorize]
    [ProducesResponseType(typeof(PagedResponse<ClassifiedAdEditSearchResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(string searchText, ClassifiedAdChangeStatusType status, int pageIndex = 1, int pageSize = 10)
    {
        var roleName = User.GetRoleName();
        var request = new ClassifiedAdEditSearchRequest(searchText, roleName, status, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS
    [HttpGet, Route("{listingId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<GetClassifiedAdEditByClassifiedAdIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEditByClassifiedId(Guid listingId)
    {
        var roleName = User.GetRoleName();
        var request = new GetClassifiedAdEditByClassifiedAdIdRequest(listingId, roleName);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // CMS
    [HttpGet, Route("{classifiedEditId:guid}/detail"), Authorize]
    [ProducesResponseType(typeof(Response<GetClassifiedAdEditByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEditByClassifiedEditId(Guid classifiedEditId)
    {
        var roleName = User.GetRoleName();
        var request = new GetClassifiedAdEditByIdRequest(classifiedEditId, roleName);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // CMS
    [HttpPut, Route("{id:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ApproveChanges(Guid id, ApproveClassifiedAdEditByIdRequest request)
    {
        request.ClassifiedEditId = id;
        request.AccountId = User.GetUserId();
        request.RoleName = User.GetRoleName();
        request.ModifiedBy = User.GetFullName();
        await sender.Send(request);
        return NoContent();
    }
}