using ClassifiedAds.API.Features.ClassifiedAds.FeedClassifiedAdElasticSearchData;
using ClassifiedAds.API.Features.ClassifiedAds.FeedClassifiedAdIdElasticSearchData;
using ClassifiedAds.API.Features.FeedElasticsearchData.FeedFilterSlugs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("feed-data"), Authorize]
public class FeedDataController(ISender sender) : ControllerBase
{
    [HttpGet, Route("feed-es")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByAccountId()
    {
        var request = new FeedClassifiedAdElasticSearchDataRequest();
        await sender.Send(request);
        return Ok();
    }

    [HttpGet, Route("{classifiedAdId:guid}/feed-es")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateEsByClassifiedAdId(Guid classifiedAdId)
    {
        var request = new FeedClassifiedAdIdElasticSearchDataRequest(classifiedAdId);
        await sender.Send(request);
        return Ok();
    }
    
    [HttpGet, Route("filter-slugs")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        await sender.Send(new FeedElasticsearchFilterSlugDataRequest());
        return NoContent();
    }
}