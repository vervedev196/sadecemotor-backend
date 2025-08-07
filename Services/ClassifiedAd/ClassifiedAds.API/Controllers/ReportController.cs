using ClassifiedAds.API.Features.Reports.GetCategoryBrandModelLocationClassifiedAdReport;
using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Features.Reports.GetActivePassiveAcceleratePackageGroupByDate;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("report"), Authorize]
public class ReportController(ISender sender) : ControllerBase
{
    [HttpGet, Route("category-brand-model-city")]
    [ProducesResponseType(typeof(Response<GetCategoryBrandModelLocationClassifiedAdReportResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategoryBrandModelLocationClassifiedAdReport(Guid? categoryId, Guid? brandId, Guid? modelId, Guid? cityId)
    {
        var request = new GetCategoryBrandModelLocationClassifiedAdReportRequest(categoryId, brandId, modelId, cityId);
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpGet, Route("active-passive-accelerate-by-date")]
    [ProducesResponseType(typeof(Response<List<GetActivePassiveAcceleratePackageGroupByDateResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActivePassiveAcceleratePackageGroupByDate(DateGroupType dateGroup, DateTime? startDate, DateTime? endDate)
    {
        var request = new GetActivePassiveAcceleratePackageGroupByDateRequest(dateGroup, startDate, endDate);
        var response = await sender.Send(request);
        return Ok(response);
    }
}