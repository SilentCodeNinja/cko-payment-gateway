using PaymentGateway.Api.Payments;

namespace PaymentGateway.Api.Models.Payments;

/// <summary>Details of a previously processed payment.</summary>
public record GetPaymentResponse
{
    /// <summary>Unique identifier for the payment.</summary>
    public required Guid Id { get; init; }

    /// <summary>The payment processing outcome (Authorized, Declined, or Rejected).</summary>
    public required PaymentStatus Status { get; init; }

    /// <summary>Last four digits of the card number (masked for security).</summary>
    public required string CardNumberLastFour { get; init; }

    /// <summary>Card expiry month.</summary>
    public required int ExpiryMonth { get; init; }

    /// <summary>Card expiry year.</summary>
    public required int ExpiryYear { get; init; }

    /// <summary>Three-letter ISO currency code.</summary>
    public required string Currency { get; init; }

    /// <summary>Payment amount in the smallest currency unit (e.g., pence, cents).</summary>
    public required int Amount { get; init; }

    /// <summary>Bank authorisation code. Empty string if payment was rejected or declined.</summary>
    public required string AuthorizationCode { get; init; }
}