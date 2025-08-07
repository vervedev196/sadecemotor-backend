using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payments.API.Features.HangiKredi.CreditTypes;
using Payments.API.Features.HangiKredi.Installments;
using Payments.API.Features.HangiKredi.InstallmentsByAmount;
using Payments.API.Features.HangiKredi.ProductDetail;
using Payments.API.Features.HangiKredi.ProductList;

namespace Payments.API.Controllers;

[ApiController, Route("hangi-kredi"), AllowAnonymous]
public class HangiKrediController(ISender sender) : ControllerBase
{
    [HttpGet, Route("credit-types")]
    [ProducesResponseType(typeof(CreditTypeResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreditTypes()
    {
        var request = new CreditTypeRequest();
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("credit-installments/{categoryId:int}")]
    [ProducesResponseType(typeof(CreditInstallmentResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreditInstallment(int categoryId)
    {
        var request = new CreditInstallmentRequest(categoryId);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet, Route("credit-installments/{categoryId:int}/{amount:int}")]
    [ProducesResponseType(typeof(CreditInstallmentResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreditInstallment(int categoryId,int amount)
    {
        var request = new CreditInstallmentByAmountRequest(categoryId, amount);
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPost, Route("product-list")]
    [ProducesResponseType(typeof(CreditInstallmentResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ProductList([FromBody] CreditProductListRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpPost, Route("product")]
    [ProducesResponseType(typeof(CreditInstallmentResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ProductList([FromBody] CreditProductDetailRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
}