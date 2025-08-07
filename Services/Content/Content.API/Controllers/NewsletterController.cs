using Content.API.Enums;
using Content.API.Features.Newsletters.Subscribe;
using Content.API.Features.Newsletters.Unsubscribe;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Content.API.Controllers;

[ApiController, Route("newsletter")]
public class NewsletterController(ISender sender) : ControllerBase
{
    // ORTAK
    [HttpPost, Route("subscribe"), AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Subscribe(SubscribeToNewletterRequest request)
    {
        await sender.Send(request);
        return NoContent();
    }

    [HttpPut, Route("unsubscribe"), AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Unsubscribe(string email, NewsletterModuleType moduleType)
    {
        var request = new UnsubscribeFromNewletterRequest(email, moduleType);
        await sender.Send(request);
        return NoContent();
    }
}