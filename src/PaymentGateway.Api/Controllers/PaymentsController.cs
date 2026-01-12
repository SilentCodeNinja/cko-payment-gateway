using Microsoft.AspNetCore.Mvc;

using PaymentGateway.Api.Bank;
using PaymentGateway.Api.Models.Payments;
using PaymentGateway.Api.Payments;

namespace PaymentGateway.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentsController : Controller
{
    private readonly IPaymentService _paymentService;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(
        IPaymentService paymentService,
        ILogger<PaymentsController> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }

    /// <summary>Retrieves payment details by ID.</summary>
    /// <param name="id">The unique payment identifier.</param>
    /// <returns>200 OK with payment details if found, or 404 Not Found if the payment doesn't exist.</returns>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetPaymentResponse?>> GetPaymentAsync(Guid id)
    {
        GetPaymentResponse? payment = await _paymentService.GetPaymentAsync(id);

        if (payment is null)
        {
            return NotFound();
        }

        return Ok(payment);
    }

    /// <summary>Processes a new payment request.</summary>
    /// <param name="request">The payment details including card information and amount.</param>
    /// <returns>
    /// 201 Created: Payment processed successfully (Authorized or Declined by bank).
    /// 400 Bad Request: Payment rejected due to validation.
    /// 502 Bad Gateway: Bank service returned an error.
    /// 503 Service Unavailable: Bank service is temporarily unavailable.
    /// </returns>
    [HttpPost]
    public async Task<ActionResult<PostPaymentResponse>> PostPaymentAsync([FromBody] PostPaymentRequest request)
    {
        try
        {
            PostPaymentResponse payment = await _paymentService.ProcessPaymentAsync(request);
            if (payment.Status == PaymentStatus.Rejected)
            {
                return BadRequest(payment);
            }

            return Created($"/api/Payments/{payment.Id}", payment);
        }
        catch (BankServiceUnavailableException ex)
        {
            _logger.LogError(ex, "Bank service unavailable while processing payment");
            return Problem(
                statusCode: 503,
                title: "Bank Service Unavailable",
                detail: "The bank service is temporarily unavailable. Please try again later.");
        }
        catch (BankServiceException ex)
        {
            _logger.LogError(ex, "Bank service error while processing payment");
            return Problem(
                statusCode: 502,
                title: "Bad Gateway",
                detail: "Unable to process payment with bank.");
        }
    }
}