using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payments.API.Features.Payments.Check;
using Payments.API.Features.Payments.Confirm;
using Payments.API.Features.Payments.CreateUrl;
using Payments.Data.Relational.Interfaces;
using Payments.Data.Relational.Specifications.Payments;
using SadeceMotor.Shared.Contracts.Payment;

namespace Payments.API.Controllers;

[ApiController, Route(""), AllowAnonymous]
public class PaymentController(ISender sender, IBus bus, IPaymentRepository paymentRepository) : ControllerBase
{
    // ORTAK
    [HttpPost, Route("create_url")]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<CreateUrlResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateUrl(CreateUrlRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }

    [HttpPost, Route("confirm")]
    [ProducesResponseType(StatusCodes.Status301MovedPermanently)]
    public async Task<IActionResult> Confirm(
        [FromForm] string? md,
        [FromForm] string? mdStatus,
        [FromForm] string? orderId,
        [FromForm] string? transactionAmount,
        [FromForm] string? islemGUID,
        [FromForm] string? islemHash)
    {
        var request = new ConfirmPaymentRequest(md, mdStatus, orderId, transactionAmount, islemGUID, islemHash);
        var response = await sender.Send(request);
        return RedirectPermanent(response.RedirectUrl);
    }
    
    // ORTAK
    [HttpPost, Route("check")]
    [ProducesResponseType(typeof(SadeceMotor.Shared.Models.Response<PaymentCheckResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Check(PaymentCheckRequest request)
    {
        var response = await sender.Send(request);
        return Ok(response);
    }
    
    [HttpGet]
    [Route("payment_completed/{paymentId}")]
    public async Task<IActionResult> Health(Guid paymentId)
    {
        var paymentSpecification = new GetPaymentByIdSpecification(paymentId, "Cart", "Cart.CartItems");
        var payment = paymentRepository.Get(paymentSpecification);
        await bus.Publish(new PaymentCompletedEvent(payment.PaymentId, payment.TransactionType, payment.Cart.ModuleItemId, payment.Cart.CartItems.Select(c => c.ItemId).ToList(), payment.Cart.CartItems.Where(w => w.ItemProductId != null).Select(c => c.ItemProductId.Value).ToList()));

        return Ok();
    }
}