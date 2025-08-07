using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.API.Features.Feeds.GetAll;
using Social.API.Features.Feeds.GetFeedByAccountId;
using Social.API.Features.Feeds.Search;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Controllers;

[ApiController, Route("feeds")]
public class FeedController(ISender sender) : ControllerBase
{
    // ORTAK ?? CMS e özel var neden gelen cms dosyasında var? kullanılıyor mu??
    [HttpGet, Route(""), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetAllFeedsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(ElasticPostFilterType? postFilterType, int pageIndex = 1, int pageSize = 10)
    {
        var accountId = User.GetUserId();
        var request = new GetAllFeedsRequest(accountId, postFilterType, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK ?? CMS e özel var neden gelen cms dosyasında var? kullanılıyor mu??
    [HttpGet, Route("search"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<SearchResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(string keyword)
    {
        var accountId = User.GetUserId();
        var request = new SearchRequest(accountId, keyword);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK ?? CMS e özel var neden gelen cms dosyasında var? kullanılıyor mu??
    [HttpGet, Route("profile"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetFeedByAccountIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyProfile(ElasticProfileFeedFilterType filterType, int pageIndex = 1, int pageSize = 10)
    {
        var request = new GetFeedByAccountIdRequest(User.GetUserId(), Guid.Empty, filterType, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK ?? CMS e özel var neden gelen cms dosyasında var? kullanılıyor mu??
    [HttpGet, Route("profile/{accountId:guid}"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(PagedResponse<GetFeedByAccountIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccountFeedById(Guid accountId, ElasticProfileFeedFilterType filterType, int pageIndex = 1, int pageSize = 10)
    {
        var request = new GetFeedByAccountIdRequest(User.GetUserId(), accountId, filterType, pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }
}