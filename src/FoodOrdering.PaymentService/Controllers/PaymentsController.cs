using FoodOrdering.PaymentService.Data;
using FoodOrdering.PaymentService.Dtos;
using FoodOrdering.PaymentService.Gateway;
using FoodOrdering.PaymentService.Services;
using FoodOrdering.Shared.Auth;
using FoodOrdering.Shared.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.PaymentService.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly PaymentDbContext _db;
    private readonly RazorpayGateway _razorpay;
    private readonly PaymentProcessor _processor;

    public PaymentsController(PaymentDbContext db, RazorpayGateway razorpay, PaymentProcessor processor)
    {
        _db = db;
        _razorpay = razorpay;
        _processor = processor;
    }

    [HttpPost("{orderNumber}/checkout")]
    public async Task<ActionResult<CheckoutDto>> Checkout(string orderNumber, CancellationToken ct)
    {
        if (!_razorpay.IsConfigured)
            throw new BadRequestException("Razorpay keys are missing. Add them to the user secrets of PaymentService.");

        var payment = await FindMyPaymentAsync(orderNumber, ct);

        if (payment.Status != PaymentStatus.Pending)
            throw new BadRequestException($"This order can't be paid, payment is {payment.Status}.");

        if (payment.RazorpayOrderId is null)
        {
            payment.RazorpayOrderId = await _razorpay.CreateOrderAsync(payment.AmountInPaise, payment.OrderNumber, ct);
            await _db.SaveChangesAsync(ct);
        }
        else if (await _razorpay.FindPaidPaymentAsync(payment.RazorpayOrderId, ct) is { } paidId)
        {
            // already paid earlier, don't take the money twice
            await _processor.MarkPaidAsync(payment, paidId, ct);
            throw new BadRequestException("This order is already paid.");
        }

        return Ok(new CheckoutDto(
            _razorpay.KeyId, payment.RazorpayOrderId, payment.AmountInPaise, payment.CustomerName, payment.CustomerEmail));
    }

    // React sends what Razorpay returned after paying
    [HttpPost("{orderNumber}/verify")]
    public async Task<IActionResult> Verify(string orderNumber, VerifyPaymentRequest request, CancellationToken ct)
    {
        var payment = await FindMyPaymentAsync(orderNumber, ct);

        if (payment.RazorpayOrderId != request.RazorpayOrderId
            || !_razorpay.IsValidSignature(request.RazorpayOrderId, request.RazorpayPaymentId, request.RazorpaySignature))
            throw new BadRequestException("Payment could not be verified.");

        // same request twice -> nothing more to do
        if (payment.Status is PaymentStatus.Pending or PaymentStatus.Cancelled)
            await _processor.MarkPaidAsync(payment, request.RazorpayPaymentId, ct);

        return NoContent();
    }

    private async Task<Payment> FindMyPaymentAsync(string orderNumber, CancellationToken ct)
    {
        // payment is created from the OrderPlaced message, so it can be a second late
        var payment = await _db.Payments.FirstOrDefaultAsync(p => p.OrderNumber == orderNumber, ct)
            ?? throw new ConflictException("Payment is still being set up. Please try again in a moment.");

        if (payment.CustomerEmail != User.GetEmail())
            throw new NotFoundException("Order not found.");

        return payment;
    }
}
