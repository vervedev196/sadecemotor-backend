using Content.API.Enums;
using Content.API.Features.QuestionAndAnswers.Create;
using Content.API.Features.QuestionAndAnswers.Delete;
using Content.API.Features.QuestionAndAnswers.GetAll;
using Content.API.Features.QuestionAndAnswers.GetById;
using Content.API.Features.QuestionAndAnswers.GetByType;
using Content.API.Features.QuestionAndAnswers.Search;
using Content.API.Features.QuestionAndAnswers.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace Content.API.Controllers;

[ApiController, Route("question_and_answer")]
public class QuestionAndAnswerController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetAllQuestionAndAnswersResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllQuestionAndAnswersRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("{questionAndAnswerId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetQuestionAndAnswerByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid questionAndAnswerId)
    {
        var request = new GetQuestionAndAnswerByIdRequest(questionAndAnswerId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route(""), Authorize]
    [ProducesResponseType(typeof(Response<CreateQuestionAndAnswerResponse>), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Create(CreateQuestionAndAnswerRequest request)
    {
        request.CreatedBy = User.GetUserId().ToString();
        var response = await sender.Send(request);
        return CreatedAtAction(nameof(GetById), new { questionAndAnswerId = response.Data.Id }, response);
    }

    [HttpPut, Route("{questionAndAnswerId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid questionAndAnswerId, UpdateQuestionAndAnswerRequest request)
    {
        request.QuestionAndAnswerId = questionAndAnswerId;
        request.ModifiedBy = User.GetEmailAddress();
        await sender.Send(request);
        return NoContent();
    }

    [HttpDelete, Route("{questionAndAnswerId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid questionAndAnswerId)
    {
        var request = new DeleteQuestionAndAnswerRequest(questionAndAnswerId, User.GetUserId().ToString());
        await sender.Send(request);
        return NoContent();
    }

    // ORTAK
    [HttpGet, Route("search"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<SearchQuestionAndAnswersResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(string? searchTerm, QuestionAnswerStatusType? status, QuestionAnswerModuleType? moduleType, int? order, int pageIndex, int pageSize)
    {
        var request = new SearchQuestionAndAnswersRequest(searchTerm, status, moduleType, order, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("{moduleType}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<GetQuestionAndAnswerByTypeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(QuestionAnswerModuleType moduleType)
    {
        var request = new GetQuestionAndAnswerByTypeRequest(moduleType);
        var response = await sender.Send(request);
        return Ok(response);
    }
}