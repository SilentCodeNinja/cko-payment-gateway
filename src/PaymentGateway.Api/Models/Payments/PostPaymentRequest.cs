namespace PaymentGateway.Api.Models.Payments;

/// <summary>Request to process a new payment.</summary>
public record PostPaymentRequest
{
    /// <summary>Card number (14-19 digits), only numberic characters.</summary>
    public required string CardNumber { get; init; }

    /// <summary>Card expiry month (1-12).</summary>
    public required int ExpiryMonth { get; init; }

    /// <summary>Card expiry year (current year or future).</summary>
    public required int ExpiryYear { get; init; }

    /// <summary>Three-letter ISO currency code.</summary>
    public required string Currency { get; init; }

    /// <summary>Payment amount in the smallest currency unit (e.g., pence, cents).</summary>
    public required int Amount { get; init; }

    /// <summary>Card verification value (3-4 digits), only numberic characters.</summary>
    public required string Cvv { get; init; }
}