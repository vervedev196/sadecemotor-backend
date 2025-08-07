using ClassifiedAds.API.Features.Menus.HomeMenu;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace ClassifiedAds.API.Controllers;

[ApiController, Route("home")]
public class HomeController(ISender sender) : ControllerBase
{
    [HttpGet, Route("menu")]
    [OutputCache(Duration = 300)]
    [ProducesResponseType(typeof(Response<HomeMenuResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFilters()
    {
        var response = await sender.Send(new HomeMenuRequest());
        return Ok(response);
    }
}