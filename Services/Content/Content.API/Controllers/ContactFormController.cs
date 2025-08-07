using Content.API.Enums;
using Content.API.Features.ContactForms.ChangeStatus;
using Content.API.Features.ContactForms.Create;
using Content.API.Features.ContactForms.GetAll;
using Content.API.Features.ContactForms.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("contact_form")]
public class ContactFormController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpPost, Route(""), AllowAnonymous, Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Create(CreateContactFormRequest request)
    {
        request.AccountId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }

    // CMS
    [HttpGet, Route(""), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllContactFormResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(string searchTerm, ContactFormStatusType? status, int pageIndex, int pageSize)
    {
        var request = new GetAllContactFormRequest(searchTerm, status, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{contactFormId:guid}"), Authorize]
    [ProducesResponseType(typeof(Response<GetContactFormByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid contactFormId)
    {
        var request = new GetContactFormByIdRequest(contactFormId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPut, Route("{contactFormId:guid}/change_status"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeStatus(Guid contactFormId, ChangeContactFormStatusRequest request)
    {
        request.ContactFormId = contactFormId;
        request.MofidiedBy = User.GetUserId().ToString();
        await sender.Send(request);
        return NoContent();
    }
}