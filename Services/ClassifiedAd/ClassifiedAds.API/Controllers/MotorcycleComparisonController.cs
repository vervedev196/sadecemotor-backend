using ClassifiedAds.API.Features.Cities.GetAll;
using ClassifiedAds.API.Features.MotorcycleComparisons.Compare;
using ClassifiedAds.API.Features.MotorcycleComparisons.GetAll;
using ClassifiedAds.API.Features.MotorcycleComparisons.GetComparisonBrandModels;
using ClassifiedAds.API.Features.MotorcycleComparisons.GetComparisonBrands;
using ClassifiedAds.API.Features.MotorcycleComparisons.GetSummaryByMotorcycleModelIds;
using ClassifiedAds.API.Features.MotorcycleComparisons.Vote;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("motorcycle_comparison")]
public class MotorcycleComparisonController(ISender sender) : ControllerBase
{
    //List - GET +
    //On Compare - POST
    //On Vote - POST +
    //Get Compare Summary By MotorcycleIds - GET +

    [HttpGet, Route("home"), AllowAnonymous]
    [OutputCache(Duration = 3600)]
    [ProducesResponseType(typeof(PagedResponse<GetAllMotorcycleComparisonsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllHome()
    {
        var request = new GetAllMotorcycleComparisonsRequest(1, 10);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpGet, Route(""), AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponse<GetAllMotorcycleComparisonsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(int pageIndex, int pageSize)
    {
        var request = new GetAllMotorcycleComparisonsRequest(pageIndex, pageSize);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpGet, Route("brands"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<GetComparisonBrandsResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBrands()
    {
        var request = new GetComparisonBrandsRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpGet, Route("brand-models/{brandId:guid}"), AllowAnonymous]
    [ProducesResponseType(typeof(Response<List<GetComparisonBrandModelsByBrandIdResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBrands(Guid brandId)
    {
        var request = new GetComparisonBrandModelsByBrandIdRequest(brandId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    // ORTAK
    [HttpGet, Route("compare"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<List<CompareMotorcyclesResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Compare([FromQuery]List<Guid> motorcycleIds, [FromQuery]List<string> motorcycleSlugs, [FromQuery]string slug)
    {
        var createdBy = User.GetEmailAddress();
        var accountId = User.GetUserId();
        if (!string.IsNullOrEmpty(slug))
        {
            motorcycleSlugs = slug.Split("-vs-").ToList();
        }
        var request = new CompareMotorcyclesRequest(motorcycleIds, motorcycleSlugs, accountId, createdBy);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    // ORTAK
    [HttpGet, Route("summary"), AllowAnonymous, Authorize]
    [ProducesResponseType(typeof(Response<GetSummaryByMotorcycleModelIdsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Summary([FromQuery]List<Guid> motorcycleModelIds)
    {
        var createdBy = User.GetEmailAddress();
        var accountId = User.GetUserId();
        var request = new GetSummaryByMotorcycleModelIdsRequest(motorcycleModelIds, accountId, createdBy);
        var response = await sender.Send(request);
        return Ok(response);
    }
   
    // ORTAK
    [HttpPut, Route("vote/{motorcycleComparisonId:guid}"), Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(Guid motorcycleComparisonId, VoteComparisonRequest request)
    {
        request.MotorcycleComparisonId = motorcycleComparisonId;
        request.ModifiedBy = User.GetEmailAddress();
        request.VotingId = User.GetUserId();
        await sender.Send(request);
        return NoContent();
    }
}