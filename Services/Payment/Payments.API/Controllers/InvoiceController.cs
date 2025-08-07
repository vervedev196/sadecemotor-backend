using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payments.API.Features.Payments.GetInvoice;

namespace Payments.API.Controllers;

[ApiController, Route("invoice"), AllowAnonymous]
public class InvoiceController(ISender sender) : ControllerBase
{
    [HttpGet("{invoiceId}")]
    public async Task<IActionResult> Index(Guid invoiceId)
    {
        var request = new GetInvoiceRequest(invoiceId);
        var response = await sender.Send(request);
        
        return new ContentResult 
        {
            ContentType = "text/html",
            Content = response.InvoiceHtml
        };
    }
}

