using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.API.Features.Feeds.GetAllByFilters;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Controllers;

[ApiController, Route("cms")]
public class CmsController(ISender sender) : ControllerBase
{
    [HttpGet, Route("feed"), Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllFeedsByFilterResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(string? keyword, ElasticPostFilterType? postFilterType, int pageIndex = 1, int pageSize = 10)
    {
        var accountId = User.GetUserId();
        var request = new GetAllFeedsByFilterRequest(accountId, keyword, postFilterType, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }
}