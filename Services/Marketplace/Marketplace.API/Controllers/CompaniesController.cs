using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Marketplace.API.Features.Companies.Create;
using Marketplace.API.Features.Companies.Delete;
using Marketplace.API.Features.Companies.GetAll;
using Marketplace.API.Features.Companies.GetById;
using Marketplace.API.Features.Companies.Update;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Marketplace.API.Features.Companies.ChangeStatus;

namespace Marketplace.API.Controllers;

[ApiController, Route("companies")]
public class CompaniesController(ISender sender) : ControllerBase
{
    // CMS Marka motodükkan listele -ortak
    [HttpGet, Route(""), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllCompaniesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllCompaniesRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{companyId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<GetCompanyByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid companyId)
    {
        var request = new GetCompanyByIdRequest(companyId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateCompanyResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] CreateCompanyRequest request)
    {
        request.CreatedBy = User.GetUserId().ToString();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(Create), response);
    }

    [HttpPut, Route("{companyId:guid}"), Authorize]
    [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid companyId, [FromForm] UpdateCompanyRequest request)
    {
        request.CompanyId = companyId;
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }

    [HttpDelete, Route("{companyId:guid}"), Authorize]
    [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid companyId)
    {
        var request = new DeleteCompanyRequest(companyId, User.GetUserId().ToString());
        await sender.Send(request);
        return NoContent();
    }

    [HttpPut, Route("change-status/{companyId:guid}"), Authorize]
    [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeStatus(Guid companyId, CompanyChangeStatusRequest request)
    {
        request.CompanyId = companyId;
        request.ModifiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }
}